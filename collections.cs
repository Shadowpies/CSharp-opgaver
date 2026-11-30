

string[] myCars = {'Dacia Logan','Opel Corsa', 'BMW X1'};
//myCars[1] = "Do a flip";

int numberOfCar = 0;

foreach (string car in myCars)
{
    for(int i = 0; i < car.Length; i++)
    {
        {
            if(car.Length > 6)
            {
                Console.WriteLine("I ain't reading allat XD");
                break;
            }
            else
            {
                Console.WriteLine(car[i]);
            }
        }
    }
    if (numberOfCar == 2)
    {
        Console.WriteLine("I'm done dawg, i ain't doing any more :/");
    }
    Console.WriteLine(car);
    numberOfCar++;
}

enum collections
{
    
}