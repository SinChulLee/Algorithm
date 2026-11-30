using System;

public class Codetree
{  
    static int[] dx = {0, -1, 0, 1};
    static int[] dy = {1, 0, -1, 0};
    static int[,] arr;
    static int N;
    static int x;
    static int y;
    static int dirnum;

    public static void Main()
    {
        // Please write your code here.
        N = int.Parse(Console.ReadLine());
        x = N/2; y = N/2;
        int cnt = 0;
        dirnum = 0;
        arr = new int[N,N];
        int len = 1;
        int stepcnt = 0;
        int turncnt = 0;
        for(int i = 0; i < N; i++)
        {
            for(int j = 0; j < N; j++)
            {
                cnt++;
                arr[x,y] = cnt;
                x += dx[dirnum];
                y += dy[dirnum];
                stepcnt++;
                if(stepcnt == len)
                {
                    stepcnt = 0;
                    turncnt++;
                    if (turncnt == 2)
                    {
                        len++;
                        turncnt = 0;
                    }
                    dirnum++;
                    if (dirnum > 3)
                        dirnum = 0;
                }
            }
        }

        for(int i = 0; i < N; i++)
        {
            for(int j = 0; j < N; j++)
            {
                Console.Write($"{arr[i,j]} ");
            }
            Console.WriteLine();
        }
    }
}
