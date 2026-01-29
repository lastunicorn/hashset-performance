namespace HashSetPerformanceDemo;

internal static class ListExtensions
{
    extension<T>(IList<T> list)
    {
        public void Shuffle()
        {
            int n = list.Count;

            while (n > 1)
            {
                n--;
                int k = Random.Shared.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}