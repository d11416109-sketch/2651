namespace _2651
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int FindDelayedArrivalTime(int arrivalTime, int delayedTime)
            {
                //return(arrivalTime + delayedTime )%24;
                //1.輸入
                //arrivalTime , delayedTime



                //2.處理
                int comput;

                comput = arrivalTime + delayedTime;
                comput = comput % 24;
                comput %= 24;

                //3.輸出
                int result;

                result = comput;

                return result;

            }
        }
    }
}
