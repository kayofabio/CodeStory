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
            lesson: new LessonDefinition(
                title: "Aprendendo o print()",
                concept: "A função print() mostra informações na saída de um programa Python.",
                howToUse: "Escreva print, abra parênteses, coloque o texto entre aspas e feche os parênteses.",
                exampleCode: "print(\"Olá!\")",
                exampleOutput: "Olá!",
                tip: "Ao executar o código na fase, o texto aparece na fala de Lia."),
            objectiveExample: "Experimente: <color=#7943CA>print</color>(<color=#B04337>\"Ola, mundo!\"</color>)",
            printOnly: true),
        new PhaseDefinition(
            chapter: "CAPITULO 02 :  PEQUENAS DESCOBERTAS",
            intro: "Lia cresceu! Agora vamos ajuda-la a contar as macas do lanche.",
            objective: "Fase 2 — Guardando numeros inteiros\n" +
                "Ajude Lia a separar as macas. " +
                "Crie uma variavel com o nome que quiser, guarde um numero inteiro e use print() para exibi-lo.",
            introLog: "> Fase 2 iniciada. Prepare seu codigo Python!",
            hint: "> DICA\nEscolha um nome para sua variavel e guarde um inteiro, sem aspas.\nExemplo: macas = 3\nprint(macas)",
            lesson: new LessonDefinition(
                title: "Aprendendo números inteiros",
                concept: "Uma variável guarda um valor. O tipo int representa números inteiros.",
                howToUse: "Escolha um nome para a variável e use = para atribuir um número. Depois, use print() para mostrar o valor.",
                exampleCode: "quantidade = 3\nprint(quantidade)",
                exampleOutput: "3",
                tip: "Escreva o número sem aspas para que o Python o trate como inteiro."),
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
            lesson: new LessonDefinition(
                title: "Aprendendo a calcular",
                concept: "+ soma, - subtrai, * multiplica e / divide.",
                howToUse: "Guarde cada resultado em uma variável e reutilize-o no cálculo seguinte. A divisão com / produz um decimal, como 3.0.",
                exampleCode: CalculationExample,
                exampleOutput: "15 12 3.0 12.0",
                tip: "No desafio, use os valores do objetivo. Escolha 2 ou 5 grupos e mantenha essa escolha ao dividir as maçãs e conferir o total."),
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
    public LessonDefinition Lesson { get; }
    public string ObjectiveExample { get; }
    public bool PrintOnly { get; }

    public PhaseDefinition(
        string chapter,
        string intro,
        string objective,
        string introLog,
        string hint,
        LessonDefinition lesson,
        string objectiveExample,
        bool printOnly)
    {
        Chapter = chapter;
        Intro = intro;
        Objective = objective;
        IntroLog = introLog;
        Hint = hint;
        Lesson = lesson;
        ObjectiveExample = objectiveExample;
        PrintOnly = printOnly;
    }
}

internal sealed class LessonDefinition
{
    public string Title { get; }
    public string Concept { get; }
    public string HowToUse { get; }
    public string ExampleCode { get; }
    public string ExampleOutput { get; }
    public string Tip { get; }

    public LessonDefinition(string title, string concept, string howToUse,
        string exampleCode, string exampleOutput, string tip)
    {
        Title = title;
        Concept = concept;
        HowToUse = howToUse;
        ExampleCode = exampleCode;
        ExampleOutput = exampleOutput;
        Tip = tip;
    }
}
