internal static class PhaseCatalog
{
    private const string CalculationExample =
        "soma = 9 + 6\n" +
        "diferenca = soma - 3\n" +
        "divisao = diferenca / 4\n" +
        "produto = divisao * 4\n" +
        "print(soma, diferenca, divisao, produto)";

    private static readonly PhaseDefinition[] phases =
    {
        new PhaseDefinition(
            chapter: "CAPITULO 01 :  PRIMEIRAS PALAVRAS",
            intro: "Toda grande historia comeca com uma pequena palavra.",
            objective: "Use print() para fazer o bebe dizer sua primeira palavra.",
            introLog: "> Tudo pronto!\nEscreva sua primeira palavra e clique em Executar.",
            hint: "> DICA\nUse print() e coloque sua mensagem entre aspas.\nExemplo: print(\"Ola, mundo!\")",
            learningTitle: "Aprendendo o print()",
            learningContent:
                "<b>O que é?</b>\n" +
                "O print() é uma função do Python usada para " +
                "mostrar informações na saída do programa.\n\n" +
                "<b>Como usar?</b>\n" +
                "Escreva print, abra parênteses, coloque o texto " +
                "entre aspas e feche os parênteses.\n\n" +
                "<b>Exemplo:</b>\n" +
                "<color=#50378B>print(\"Olá!\")</color>\n\n" +
                "<b>Resultado:</b>\nOlá!\n\n" +
                "<i>Dica: não esqueça as aspas e os parênteses.</i>",
            exampleCode: "print(\"Olá!\")",
            objectiveExample: "Experimente: <color=#7943CA>print</color>(<color=#B04337>\"Ola, mundo!\"</color>)",
            printOnly: true),
        new PhaseDefinition(
            chapter: "CAPITULO 02 :  PEQUENAS DESCOBERTAS",
            intro: "Lia cresceu! Agora vamos ajuda-la a contar as macas do lanche.",
            objective: "Fase 2 — Guardando numeros inteiros\n" +
                "Ajude Lia a separar as macas. " +
                "Crie a variavel inteira quantidade e use print() para exibi-la.",
            introLog: "> Fase 2 iniciada. Prepare seu codigo Python!",
            hint: "> DICA\nCrie uma variavel inteira, sem aspas, e mostre seu valor.\nquantidade = 3\nprint(quantidade)",
            learningTitle: "Aprendendo números inteiros",
            learningContent:
                "<b>O que é?</b>\n" +
                "Uma variável guarda um valor que pode ser usado " +
                "durante a execução do programa. O tipo int " +
                "representa números inteiros.\n\n" +
                "<b>Como usar?</b>\n" +
                "Escolha um nome para a variável e atribua um número.\n\n" +
                "<b>Exemplo:</b>\n" +
                "<color=#50378B>quantidade = 3\n" +
                "print(quantidade)</color>\n\n" +
                "<b>Resultado:</b>\n3\n\n" +
                "<i>Dica: não coloque aspas ao redor do número " +
                "se quiser armazenar um inteiro.</i>",
            exampleCode: "quantidade = 3\nprint(quantidade)",
            objectiveExample: "quantidade = 3; <color=#7943CA>print</color>(quantidade)",
            printOnly: false),
        new PhaseDefinition(
            chapter: "CAPITULO 03 :  APRENDENDO A CALCULAR",
            intro: "O piquenique vai começar! Lia quer dividir as maçãs entre os grupos.",
            objective: "Fase 3 — Aprendendo a calcular\n" +
                "Ajude Lia a organizar as maçãs do piquenique.\n" +
                "1. Some as 8 maçãs de uma cesta com as 4 da outra e guarde em juntas.\n" +
                "2. Separe 2 maçãs de juntas e guarde o que sobrou em restantes.\n" +
                "3. Escolha grupos = 2 ou grupos = 5. Divida restantes pelo número de grupos e guarde em por_grupo.\n" +
                "4. Multiplique por_grupo pelo número de grupos para conferir o total em reunidas.\n" +
                "Use print() para mostrar juntas, restantes, por_grupo e reunidas.",
            introLog: "> Fase 3 iniciada. Use +, -, * e / para organizar as maçãs.\nRole o objetivo para ver todas as etapas.",
            hint: "> DICA\nComece somando as maçãs em juntas. Reaproveite esse valor na subtração. " +
                "Use a mesma variável grupos para dividir as maçãs e conferir o total pela multiplicação.",
            learningTitle: "Aprendendo a calcular",
            learningContent:
                "<b>Os quatro operadores</b>\n" +
                "+ soma, - subtrai, * multiplica e / divide.\n\n" +
                "<b>Como usar?</b>\n" +
                "Guarde o resultado de cada cálculo em uma variável. Você pode usar o valor dessa variável no próximo cálculo.\n\n" +
                "<b>Exemplo:</b>\n" +
                "<color=#50378B>" + CalculationExample + "</color>\n\n" +
                "<b>Resultado:</b>\n15 12 3.0 12.0\n\n" +
                "O operador / devolve um número com casas decimais, como 3.0.\n\n" +
                "<b>A escolha da Lia</b>\n" +
                "O exemplo usa números diferentes. No desafio, siga os valores e os nomes do objetivo. " +
                "Você decide se as maçãs vão para 2 ou 5 grupos. " +
                "Use a mesma quantidade de grupos para repartir as maçãs e conferir o total.",
            exampleCode: CalculationExample,
            objectiveExample: "Exemplo: soma = 9 <color=#7943CA>+</color> 6",
            printOnly: false),
    };

    public static int Count => phases.Length;

    public static PhaseDefinition Get(int phase)
    {
        return phase >= 1 && phase <= Count ? phases[phase - 1] : null;
    }
}

internal sealed class PhaseDefinition
{
    public string Chapter { get; }
    public string Intro { get; }
    public string Objective { get; }
    public string IntroLog { get; }
    public string Hint { get; }
    public string LearningTitle { get; }
    public string LearningContent { get; }
    public string ExampleCode { get; }
    public string ObjectiveExample { get; }
    public bool PrintOnly { get; }

    public PhaseDefinition(
        string chapter,
        string intro,
        string objective,
        string introLog,
        string hint,
        string learningTitle,
        string learningContent,
        string exampleCode,
        string objectiveExample,
        bool printOnly)
    {
        Chapter = chapter;
        Intro = intro;
        Objective = objective;
        IntroLog = introLog;
        Hint = hint;
        LearningTitle = learningTitle;
        LearningContent = learningContent;
        ExampleCode = exampleCode;
        ObjectiveExample = objectiveExample;
        PrintOnly = printOnly;
    }
}
