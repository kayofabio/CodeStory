
import ast
from collections import Counter
import contextlib
import io
import json
import re
import runpy
import sys


def operadores_por_variavel(arvore):
    operadores = {}
    for instrucao in arvore.body:
        if isinstance(instrucao, ast.Assign):
            alvos = instrucao.targets
        elif isinstance(instrucao, (ast.AnnAssign, ast.AugAssign)) and instrucao.value is not None:
            alvos = [instrucao.target]
        else:
            continue

        usados = {
            type(no.op) for no in ast.walk(instrucao.value)
            if isinstance(no, ast.BinOp)
        }
        if isinstance(instrucao, ast.AugAssign):
            usados.add(type(instrucao.op))
        for alvo in alvos:
            if isinstance(alvo, ast.Name):
                operadores[alvo.id] = usados

    return operadores


def avaliar_piquenique(arvore, variaveis, saida):
    grupos = variaveis.get("grupos")
    if type(grupos) is not int or grupos not in (2, 5):
        return 0, "Escolha 2 ou 5 grupos e guarde esse número inteiro na variável grupos."

    etapas = (
        ("juntas", ast.Add, "+", 12, "Junte as 8 maçãs de uma cesta com as 4 da outra."),
        ("restantes", ast.Sub, "-", 10, "Retire 2 maçãs de juntas."),
        ("por_grupo", ast.Div, "/", 10 / grupos, "Divida restantes pelo número de grupos."),
        ("reunidas", ast.Mult, "*", 10, "Multiplique por_grupo pelo número de grupos."),
    )
    operadores = operadores_por_variavel(arvore)
    for nome, operacao, simbolo, esperado, dica in etapas:
        valor = variaveis.get(nome)
        if operacao not in operadores.get(nome, ()):
            return 0, f"Use o operador {simbolo} ao calcular {nome}. {dica}"
        if type(valor) not in (int, float) or valor != esperado:
            return 0, f"Confira o cálculo de {nome}. {dica}"

    numeros = re.findall(
        r"(?<![\w.])[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?(?![\w.])",
        saida,
    )
    impressos = Counter(float(numero) for numero in numeros)
    esperados = Counter(etapa[3] for etapa in etapas)
    if esperados - impressos:
        return 0, "Use print() para mostrar os quatro resultados: juntas, restantes, por_grupo e reunidas."

    return grupos, ""


caminho_codigo = sys.argv[1]
captura = io.StringIO()
apenas_print = "--apenas-print" in sys.argv[2:]
piquenique = "--piquenique" in sys.argv[2:]

if apenas_print or piquenique:
    with open(caminho_codigo, encoding="utf-8-sig") as arquivo:
        arvore = ast.parse(arquivo.read(), filename=caminho_codigo)

# Only direct print calls with literal arguments are taught in the first lesson.
if apenas_print:
    def print_permitido(instrucao):
        if not isinstance(instrucao, ast.Expr):
            return False
        chamada = instrucao.value
        return (
            isinstance(chamada, ast.Call)
            and isinstance(chamada.func, ast.Name)
            and chamada.func.id == "print"
            and all(isinstance(arg, ast.Constant) for arg in chamada.args)
            and all(
                item.arg in ("sep", "end") and isinstance(item.value, ast.Constant)
                for item in chamada.keywords
            )
        )

    if not all(print_permitido(item) for item in arvore.body):
        print("__UNITY_RESULT__" + json.dumps({
            "saida": "",
            "erro": "FASE1_APENAS_PRINT: comando ainda nao aprendido",
            "temQuantidade": False,
            "quantidade": 0
        }))
        sys.exit(0)

with contextlib.redirect_stdout(captura):
    variaveis = runpy.run_path(
        caminho_codigo,
        run_name="__main__"
    )

# The lesson teaches integer variables, not a mandatory identifier. Use the
# first integer in definition order; runpy's metadata contains no integer values.
# Keep the JSON field names for compatibility with the Unity result model.
quantidade = next((valor for valor in variaveis.values() if type(valor) is int), None)
tem_quantidade = type(quantidade) is int

resposta = {
    "saida": captura.getvalue(),
    "temQuantidade": tem_quantidade,
    "quantidade": quantidade if tem_quantidade else 0
}

if piquenique:
    grupos, orientacao = avaliar_piquenique(arvore, variaveis, resposta["saida"])
    resposta["gruposPiquenique"] = grupos
    resposta["orientacaoPiquenique"] = orientacao

print(
    "__UNITY_RESULT__" +
    json.dumps(resposta, ensure_ascii=False)
)
