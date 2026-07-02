public class Counter
{
    public int value {get;set;}

    public Counter(int startValue)
    {
        value = startValue;
    }

    public void Increase()
    {
        value++;
    }

    public void Decrease()
    {
        value--;
    }

    public void Increase(int Increase)
    {
        Increase+=Increase;
    }

    public void Decrease(int decreaseBy)
    {
        decreaseBy-=decreaseBy;
    }
}