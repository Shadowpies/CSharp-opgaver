

int total = 10;
int count = 4;

double Average = CalculateAverage(total, count);
Console.WriteLine($"Average: {Average}");

static double CalculateAverage(int total, int count)
{
    double result = (double) total / count;
    return result;
}