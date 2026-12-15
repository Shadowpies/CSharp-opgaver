public abstract class Animal
{
    
    public abstract string MakeSound(); 

}

public class Cat : Animal
{

    public override string MakeSound()
    {
        return "Meow Meow";
    }
}

public class Maine_Coon : Cat
{
    public override string MakeSound()
    {
        return "Meow Meow (Mogged)";
    }
}

public class Egyptian_Mau : Cat
{
    public override string MakeSound()
    {
        return "Meow Meow (Fancy)";
    }
}




public class Collie : Dog
{
    public override string MakeSound()
    {
        return "Woof Woof (Farm)";
    }
}


public class Labrador : Dog
{
    public override string MakeSound()
    {
       return "Woof Woof (Fat/Hunt)";
    }

}


public class Dog : Animal
{

    public override string MakeSound()
    {
        return "Woof Woof";   
    }
}

class Program
{

    static void Main()
    {

        List<Animal> Animals = new();
        Animals.Add(new Dog());
        Animals.Add(new Cat());

        Animals.Add(new Collie());
        Animals.Add(new Labrador());

        Animals.Add(new Maine_Coon());
        Animals.Add(new Egyptian_Mau());

        foreach (Animal animals in Animals)
        {
            Console.WriteLine(animals + " made this sound: " + animals.MakeSound());
        }
    }
}