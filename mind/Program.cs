using SistemaHabitos.Models;
using SistemaHabitos.Repositories;
using SistemaHabitos.Services;

var habitRepo = new HabitRepository();
var metaRepo = new MetaRepository();
var habitService = new HabitService(habitRepo);
var metaService = new MetaService(metaRepo, habitRepo);

while (true)
{
    Console.WriteLine("\n=== Sistema de Hábitos ===");
    Console.WriteLine("1 - Criar Hábito");
    Console.WriteLine("2 - Marcar Hábito como Concluído Hoje");
    Console.WriteLine("3 - Listar Hábitos Ativos");
    Console.WriteLine("4 - Criar Meta");
    Console.WriteLine("5 - Ver Progresso da Meta");
    Console.WriteLine("6 - Ver Status da Meta");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha: ");

    string? op = Console.ReadLine();

    switch (op)
    {
        case "1":
            Console.Write("Título: ");
            var titulo = Console.ReadLine();

            Console.WriteLine("Informe dias da semana separados por vírgula (ex: Monday,Wednesday,Friday):");
            var diasStr = Console.ReadLine().Split(',');

            var dias = diasStr
                .Select(d => Enum.Parse<DayOfWeek>(d.Trim(), true))
                .ToList();

            var habit = new Habit
            {
                Titulo = titulo,
                Frequencia = dias
            };

            habitRepo.Add(habit);

            Console.WriteLine("Hábito criado com sucesso!");
            break;

        case "2":
            var ativos = habitRepo.GetAtivos();
            if (!ativos.Any())
            {
                Console.WriteLine("Nenhum hábito ativo.");
                break;
            }

            Console.WriteLine("Escolha um hábito:");
            for (int i = 0; i < ativos.Count; i++)
                Console.WriteLine($"{i + 1} - {ativos[i].Titulo}");

            Console.Write("Opção: ");
            int indice = int.Parse(Console.ReadLine()) - 1;

            var selecionado = ativos[indice];
            habitService.MarcarConcluidoHoje(selecionado);

            break;

        case "3":
            var lista = habitRepo.GetAtivos();
            foreach (var h in lista)
            {
                Console.WriteLine($"\nTítulo: {h.Titulo}");
                Console.WriteLine($"Frequência: {string.Join(", ", h.Frequencia)}");
                Console.WriteLine($"Streak: {h.Streak}");
            }
            break;

        case "4":
            Console.Write("Título da Meta: ");
            var tMeta = Console.ReadLine();

            Console.Write("Data de início (yyyy-mm-dd): ");
            var inicio = DateOnly.Parse(Console.ReadLine());

            Console.Write("Data de fim (yyyy-mm-dd): ");
            var fim = DateOnly.Parse(Console.ReadLine());

            var todosHabitos = habitRepo.Habitos;

            Console.WriteLine("Selecione os hábitos (ex: 1,3,4):");
            for (int i = 0; i < todosHabitos.Count; i++)
                Console.WriteLine($"{i + 1} - {todosHabitos[i].Titulo}");

            var selecionadosStr = Console.ReadLine().Split(',');
            var habitosEscolhidos = selecionadosStr
                .Select(i => todosHabitos[int.Parse(i) - 1])
                .ToList();

            var meta = metaService.CriarMeta(tMeta, inicio, fim, habitosEscolhidos);

            Console.WriteLine("Meta criada com sucesso!");
            break;

        case "5":
            foreach (var m in metaRepo.Metas)
            {
                Console.WriteLine($"\nMeta: {m.Titulo}");
                Console.WriteLine($"Progresso: {metaService.CalcularProgresso(m)}%");
            }
            break;

        case "6":
            foreach (var m in metaRepo.Metas)
            {
                Console.WriteLine($"\nMeta: {m.Titulo}");
                Console.WriteLine($"Status: {metaService.Status(m)}");
            }
            break;

    }
    
    if (op == "0")
    {
        break;
    }
}
