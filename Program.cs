double Altura, Peso, Imc;

Console.Write("Altura (m)..: ");
Altura = Convert.ToDouble(Console.ReadLine());

Console.Write("Peso (kg)...: ");
Peso = Convert.ToDouble(Console.ReadLine());

Imc = Peso / Math.Pow(Altura, 2);

Console.WriteLine($"\nIMC: {Imc:N1} kg/m²");