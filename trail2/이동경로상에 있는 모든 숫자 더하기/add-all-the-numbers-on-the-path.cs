using System;

public class Codetree
{  
    static int[,] arr;
    static int N;
    static int T;
    static int x;
    static int y;
    static int dirnum;
    // 북동남서
    static int[] dx = {-1, 0, 1, 0};
    static int[] dy = {0, 1, 0, -1};
    
    public static bool InRange(int x, int y)
    {
        return 0 <= x && x < N && 0 <= y && y < N;
    }

    public static void Main()
    {
        // Please write your code here.
        string[] input = Console.ReadLine().Split();
        N = int.Parse(input[0]);
        T = int.Parse(input[1]);
        string input2 = Console.ReadLine();
        arr = new int[N,N];
        x = N/2; y = N/2;
        for(int i = 0; i < N; i++)
        {
            string[] input3 = Console.ReadLine().Split();
            for(int j = 0; j < N; j++)
            {
                arr[i,j] = int.Parse(input3[j]);
            }
        }

        dirnum = 0;
        int ans = 0;
        ans += arr[x,y];
        for(int i = 0; i < T; i++)
        {
            if(input2[i] == 'L')
            {
                dirnum--;
                if(dirnum < 0)
                    dirnum = 3;
            }
            else if(input2[i] == 'R')
            {
                dirnum++;
                if(dirnum > 3)
                    dirnum = 0;
            }
            else
            {
                x += dx[dirnum];
                y += dy[dirnum];
                if(!InRange(x,y))
                {
                    x -= dx[dirnum];
                    y -= dy[dirnum];
                }
                else
                {
                    ans += arr[x,y];
                }
            }
        }

        Console.Write(ans);
    }
}
