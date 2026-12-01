using System;
using System.Globalization;

Console.WriteLine("==================================");
Console.WriteLine(" SISTEMA DE AGENDAMENTO VIDA PET");
Console.WriteLine("==================================");

bool executando = true;

while (executando)
{
    Console.WriteLine();
    Console.WriteLine("1 - Marcar Consulta");
    Console.WriteLine("2 - Sair");
    Console.Write("Escolha uma opcao: ");

    int.TryParse(Console.ReadLine(), out int opcao);

    switch (opcao)
    {
        case 1:

            Console.Write("Nome:");
            string nome = Console.ReadLine();

            Console.Write("Data (dd/mm/yyyy): ");
            string dataStr = Console.ReadLine();

            Console.Write("Horario (HH:mm): ");
            string horarioStr = Console.ReadLine();

            bool dataValida = DateTime.TryParse(dataStr, out DateTime data);

            bool horarioValido = TimeSpan.TryParse(horarioStr, out TimeSpan horario);

            if (!dataValida || !horarioValido)
            {
                Console.WriteLine("Data ou horario invalido");
                break;
            }

            DateTime consulta = data.Date.Add(horario);
            DateTime agora = DateTime.Now;
            TimeSpan horarioInicio = new TimeSpan(8, 0, 0);
            TimeSpan horarioFinal = new TimeSpan(17, 30, 0);
            int duracaoMinutos = 30;

            if (consulta < agora)
            {
                Console.WriteLine("Nao e possivel agendar uma consulta no passado.");
            }
            else if (data.DayOfWeek == DayOfWeek.Saturday || data.DayOfWeek == DayOfWeek.Sunday)
            {
                Console.WriteLine("A clinica atende somente de segunda a sexta-feira.");
            }
            else if (horario < horarioInicio || horario > horarioFinal)
            {
                Console.WriteLine("O horario deve comecar entre 08:00 e 17:30.");
            }
            else
            {
                TimeSpan fimConsulta = horario.Add(TimeSpan.FromMinutes(duracaoMinutos));
                Console.WriteLine("Consulta valida");
                Console.WriteLine($"Nome: {nome}");
                Console.WriteLine("Inicio: " + horario.ToString(@"hh\:mm"));
                Console.WriteLine("Termino: " + fimConsulta.ToString(@"hh\:mm"));
            }
            break;

        case 2:
           
                executando = false;
                Console.WriteLine("Programa encerrado.");
                break;
            
        default: Console.WriteLine("Opcao Invalida");
            break;

    }
}
