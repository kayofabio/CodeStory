"""Run with: python -m unittest discover -s Tests -p test_first_words.py"""
import json
from pathlib import Path
import subprocess
import sys
import tempfile
import unittest


WRAPPER = Path(__file__).resolve().parents[1] / "Assets/StreamingAssets/python_wrapper.py"
CALCULOS = (
    "juntas = 8 + 4\n"
    "restantes = juntas - 2\n"
    "grupos = 2\n"
    "por_grupo = restantes / grupos\n"
    "reunidas = por_grupo * grupos\n"
)
MOSTRAR_CALCULOS = "print(juntas, restantes, por_grupo, reunidas)"


class FirstWordsTests(unittest.TestCase):
    def run_code(self, code, restricted=True, *, picnic=False):
        options = ["--apenas-print"] if restricted else []
        if picnic:
            options.append("--piquenique")
        with tempfile.TemporaryDirectory() as directory:
            script = Path(directory) / "lesson.py"
            script.write_text(code, encoding="utf-8")
            result = subprocess.run(
                [sys.executable, "-X", "utf8", str(WRAPPER), str(script)]
                + options,
                capture_output=True, text=True, encoding="utf-8", timeout=5,
            )
        if result.returncode:
            return result.stderr
        return json.loads(result.stdout.split("__UNITY_RESULT__")[-1])

    def test_print_and_comments(self):
        result = self.run_code('# comentario\nprint("Ola, Lia!")\nprint("print(input())", 3, sep=" / ")')
        self.assertEqual(result["saida"], 'Ola, Lia!\nprint(input()) / 3\n')

    def test_comments_only(self):
        self.assertEqual(self.run_code("# aprendendo")["saida"], "")

    def test_other_constructs_are_rejected_before_any_output(self):
        for code in [
            'nome = "Lia"', 'import math', 'input()', 'print(input())',
            'print(1 + 2)', 'for i in range(2): print(i)',
            'if True: print("Ola")', 'print(str(3))',
            'print(f"{1 + 2}")', 'print("oi".upper())',
            'print((nome := "Lia"))', 'print = 3', 'pass',
        ]:
            with self.subTest(code=code):
                result = self.run_code('print("nao deve executar")\n' + code)
                self.assertTrue(result["erro"].startswith("FASE1_APENAS_PRINT:"))
                self.assertEqual(result["saida"], "")

    def test_syntax_errors_keep_original_feedback(self):
        self.assertIn("SyntaxError", self.run_code("print("))

    def test_phase_two_still_accepts_variables_and_arithmetic(self):
        result = self.run_code("quantidade = 1 + 2\nprint(quantidade)", restricted=False)
        self.assertEqual(result["saida"], "3\n")
        self.assertTrue(result["temQuantidade"])
        self.assertEqual(result["quantidade"], 3)

    def test_phase_two_accepts_any_integer_variable_name(self):
        for name in ["macas", "total", "x", "minhas_macas", "maçãs", "_lanche"]:
            with self.subTest(name=name):
                result = self.run_code(f"{name} = 3\nprint({name})", restricted=False)
                self.assertTrue(result["temQuantidade"])
                self.assertEqual(result["quantidade"], 3)
                self.assertEqual(result["saida"], "3\n")

    def test_phase_two_rejects_non_integer_variables(self):
        for code in ['macas = "3"\nprint(macas)', 'macas = 3.0\nprint(macas)',
                     'macas = True\nprint(macas)', 'print(3)']:
            with self.subTest(code=code):
                self.assertFalse(self.run_code(code, restricted=False)["temQuantidade"])

    def test_phase_two_preserves_values_and_definition_order(self):
        for value in [-2, 0, 3, 5]:
            result = self.run_code(f"macas = {value}\nprint(macas)", restricted=False)
            self.assertEqual(result["quantidade"], value)
        result = self.run_code('nome = "Lia"\nmacas = 2\nquantidade = 8\nmacas = 4\nprint(macas)', restricted=False)
        self.assertEqual(result["quantidade"], 4)

    def test_picnic_accepts_both_group_sizes(self):
        for groups, output in [(2, "12 10 5.0 10.0\n"), (5, "12 10 2.0 10.0\n")]:
            with self.subTest(groups=groups):
                code = CALCULOS.replace("grupos = 2", f"grupos = {groups}") + MOSTRAR_CALCULOS
                result = self.run_code(code, restricted=False, picnic=True)
                self.assertEqual(result["saida"], output)
                self.assertEqual(result["gruposPiquenique"], groups)
                self.assertEqual(result["orientacaoPiquenique"], "")

    def test_picnic_accepts_labeled_results_on_separate_lines(self):
        code = CALCULOS + (
            'print("Cestas:", juntas)\n'
            'print("Restaram:", restantes)\n'
            'print(f"Por grupo: {por_grupo:g}")\n'
            'print("Total conferido:", reunidas)'
        )
        result = self.run_code(code, restricted=False, picnic=True)
        self.assertEqual(result["gruposPiquenique"], 2)

    def test_picnic_requires_arithmetic_and_correct_values(self):
        for before, after, guidance in [
            ("8 + 4", "12", "operador +"),
            ("8 + 4", "8 + 4\njuntas = 12", "operador +"),
            ("juntas - 2", "juntas - 1", "cálculo de restantes"),
            ("restantes / grupos", "restantes // grupos", "operador /"),
            ("por_grupo * grupos", "10", "operador *"),
            ("grupos = 2", "grupos = 4", "Escolha 2 ou 5"),
        ]:
            with self.subTest(replacement=after):
                code = CALCULOS.replace(before, after) + MOSTRAR_CALCULOS
                result = self.run_code(code, restricted=False, picnic=True)
                self.assertEqual(result["gruposPiquenique"], 0)
                self.assertIn(guidance, result["orientacaoPiquenique"])

    def test_picnic_requires_output_for_all_results(self):
        for output in ["", "print(120, restantes, por_grupo, reunidas)", "print(juntas, restantes, por_grupo)"]:
            with self.subTest(output=output):
                result = self.run_code(CALCULOS + output, restricted=False, picnic=True)
                self.assertEqual(result["gruposPiquenique"], 0)
                self.assertIn("print()", result["orientacaoPiquenique"])

    def test_picnic_preserves_division_by_zero_error(self):
        code = CALCULOS.replace("grupos = 2", "grupos = 0") + MOSTRAR_CALCULOS
        self.assertIn("ZeroDivisionError", self.run_code(code, restricted=False, picnic=True))


if __name__ == "__main__":
    unittest.main()
