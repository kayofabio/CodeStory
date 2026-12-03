
public class PhaseEvaluator
{
    private const int LimiteCaracteres = 30;

    public ResultadoFase Avaliar(int fase, PythonExecutionResult resultado)
    {
        if (string.IsNullOrEmpty(resultado.saida))
        {
            return new ResultadoFase(null, null, null, concluida: false,
                feedback: "> Codigo executado com sucesso, sem saida.");
        }

        switch (fase)
        {
            case 1:
                return AvaliarFase1(resultado.saida);
            case 2:
                if (resultado.temQuantidade)
                {
                    return AvaliarFase2(resultado.quantidade);
                }

                return new ResultadoFase(null, null, null, concluida: false,
                    feedback: "> Crie uma variavel com um numero inteiro, usando o nome que quiser, e mostre seu valor com print().");
            case 3:
                return AvaliarPiquenique(resultado);
            default:
                return new ResultadoFase(null, null, null, concluida: false,
                    feedback: "> Esta fase ainda nao esta implementada.");
        }
    }

    private ResultadoFase AvaliarPiquenique(PythonExecutionResult resultado)
    {
        switch (resultado.gruposPiquenique)
        {
            case 2:
                return new ResultadoFase(
                    "Cinco maçãs para cada grupo!",
                    "Piquenique pronto!",
                    "Lia montou duas cestas com cinco maçãs cada. Há uma cesta em cada ponta da toalha."
                );
            case 5:
                return new ResultadoFase(
                    "Duas maçãs para cada grupo!",
                    "Maçãs para cinco grupos",
                    "Lia preparou cinco porções com duas maçãs cada. Os grupos levam suas porções para brincar no parque."
                );
            default:
                string orientacao = string.IsNullOrEmpty(resultado.orientacaoPiquenique)
                    ? "Confira os cálculos do piquenique e mostre os resultados com print()."
                    : resultado.orientacaoPiquenique;
                return new ResultadoFase(null, null, null, concluida: false, feedback: "> " + orientacao);
        }
    }

    public ResultadoFase AvaliarFase1(string saida)
    {
        if (saida.Length > LimiteCaracteres)
        {
            string fala = saida.Substring(0, LimiteCaracteres) + "...";

            return new ResultadoFase(
                fala,
                "Um pequeno tropeco",
                "Lia queria falar muita coisa, mas acabou se enrolando nas palavras."
            );
        }

        return new ResultadoFase(
            saida,
            null,
            null
        );
    }


    public ResultadoFase AvaliarFase2(int quantidade)
    {
        if (quantidade < 0)
        {
            return new ResultadoFase(
                "",
                "Quantidade invalida",
                "A quantidade de macas nao pode ser negativa.",
                concluida: false
            );
        }

        if (quantidade == 0)
        {
            return new ResultadoFase(
                "Nao estou com fome!",
                "Macas para depois",
                "Lia decide guardar as macas para outro momento."
            );
        }

        if (quantidade <= 3)
        {
            return new ResultadoFase(
                "Que lanche gostoso!",
                "Um lanche na medida",
                "Lia separou macas suficientes para um pequeno lanche."
            );
        }

        return new ResultadoFase(
            "Sao muitas macas!",
            "Vamos guardar algumas",
            "Rosa sugere guardar algumas macas para depois."
        );
    }

}

public class ResultadoFase
{
    public string Fala { get; }
    public string TituloFinal { get; }
    public string MensagemFinal { get; }
    public bool Concluida { get; }
    public string Feedback { get; }

    public ResultadoFase(
        string fala,
        string tituloFinal,
        string mensagemFinal,
        bool concluida = true,
        string feedback = null)
    {
        Fala = fala;
        TituloFinal = tituloFinal;
        MensagemFinal = mensagemFinal;
        Concluida = concluida;
        Feedback = feedback;
    }

    public bool TemFinalAlternativo =>
        !string.IsNullOrEmpty(TituloFinal);
}
