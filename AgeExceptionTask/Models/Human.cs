using ExceptionTask.Exceptions;

namespace ExceptionTask.Models;

public class Human
{
    public string Name { get; set; }
    public string Surname { get; set; }
    private int _age;
    public int Age
    {
      get
      {
        return _age;
      }
      set
      {
          if(value <= 0)
          {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Yas 0-dan boyuk olmalidir");
          }
          _age = value;
      }
    }

   
}