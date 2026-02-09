class Program
{
  private static string userName = "";
    static void Main(string[] args)
    {
        InputUserName();
        InputUserCompleteName();
        Calc();
        CharLengthInput();
        PlateValidation();
    }

    private static void InputUserName()
    {
        Console.WriteLine("Digite seu nome de usuário: ");
        userName = Console.ReadLine();
        Console.WriteLine($"Olá, {userName}! Seja muito bem-vindo!");
    }

    private static void InputUserCompleteName()
    {
        
        Console.WriteLine("Digite seu sobrenome: ");
        string userLastName = Console.ReadLine();
        Console.WriteLine($"Olá, {userName} {userLastName}! Seja muito bem-vindo!");
    }

    private static void Calc()
    {
      int number1 = 5;
      int number2 = 3;

      Console.WriteLine($"A soma de {number1} e {number2} é {number1 + number2}");
      Console.WriteLine($"A subtração de {number1} e {number2} é {number1 - number2}");
      Console.WriteLine($"A multiplicação de {number1} e {number2} é {number1 * number2}");
      Console.WriteLine($"A divisão de {number1} e {number2} é {number1 / number2}");
      Console.WriteLine($"O resto da divisão de {number1} e {number2} é {number1 % number2}");
    
    }

    private static void CharLengthInput()
    {
      Console.WriteLine("Digite palavras separadas por espaço: ");
      string words = Console.ReadLine();
      string[] wordsArray = words.Split(' ');
      
      foreach (string word in wordsArray)
      {
        Console.WriteLine($"A palavra {word} tem {word.Length} caracteres");
      }
    }

    private static void PlateValidation()
    {
      List<string> numbers = new List<string>{"1","2","3","4","5","6","7","8","9","0"};

     
      Console.WriteLine("Digite a placa do veículo sem espaços e hifen: ");
      string plate = Console.ReadLine();

      if(plate.ToString().Length != 7)
      {
        Console.WriteLine("Placa inválida");
        return;
      }

      string[] lettersInStartPlate = plate.Substring(0, 3).Split("");
      string numbersInEndPlate = $"{plate[3]}{plate[4]}{plate[5]}{plate[6]}".ToString();



      bool isValidPlate = true;

      for(int i = 0; i < lettersInStartPlate.Length; i++)
      {
        if(numbers.Contains(lettersInStartPlate[i]))
        {
          isValidPlate = false;
          break;
        }
      }  

      for(int i = 0; i < 4; i++)
      {
       
        if(!numbers.Contains(numbersInEndPlate[i].ToString()))
        {
          isValidPlate = false;
          break;
        }
      }

      if(!isValidPlate)
      {
        Console.WriteLine("Placa inválida");
        return;
      }

    Console.WriteLine("Placa válida :)");

  }
}
