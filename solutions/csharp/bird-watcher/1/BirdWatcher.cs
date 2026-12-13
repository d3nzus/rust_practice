class BirdCount
{
    private int[] birdsPerDay;
    private int dayCount;

    public BirdCount(int[] birdsPerDay)
    {
        this.birdsPerDay = birdsPerDay;
        this.dayCount = birdsPerDay.Length;
    }

    public static int[] LastWeek()
    {
        return [0, 2, 5, 3, 7, 8, 4];
    }

    public int Today()
    {
        return birdsPerDay[dayCount-1];
    }

    public void IncrementTodaysCount()
    {
        int today = birdsPerDay[dayCount-1];
        birdsPerDay[dayCount-1] = today + 1 ;
    }

    public bool HasDayWithoutBirds()
    {
        for (int x = 0; x < dayCount; x++)
        {
            if (birdsPerDay[x] == 0)
            {
                return true;
            }
        }
        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int total_birds = 0;
        for(int x = 0; x < numberOfDays; x++)
        {
            total_birds += birdsPerDay[x];
        }
        return total_birds;
    }

    public int BusyDays()
    {
        int busy_days = 0;
         for(int x = 0; x < dayCount; x++)
        {
            if (birdsPerDay[x] >= 5)
            {
                busy_days++;
            }
        }
        return busy_days;
    }
}
