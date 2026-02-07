// .1
// int max = int.MinValue;
// while(true)
// {
//     int a =Convert.ToInt32(Console.ReadLine());
//     if (a==0) break;
//     if(a>max) max=a;
// }
// Console.WriteLine(max);


// .2
//     string[] input = Console.ReadLine().Split();
//     int a = int.Parse(input[0]);
//     int b = int.Parse(input[1]);  
//     int cnt = 0;
//     int all = 1;
//     for (int i = 0; i <= b; i++)
// {
//     cnt += all;
//     all *= a;
// }
// Console.WriteLine(cnt);


// .3
// int sum=0;
// int cnt=0;
// while (true)
// {
//     int a=int.Parse(Console.ReadLine());
//     if (a==0)
//     {
//         cnt++;
//         if (cnt==2)
//         {
//             break;
//         }
//     }
//     sum+=a;
// }
// System.Console.WriteLine(sum);


// .4
// int n = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[n];
// string[] array = Console.ReadLine().Split();
// for (int i = 0; i < n; i++){
//     arr[i] = Convert.ToInt32(array[i]);
// }
// bool name = false;
// for (int i = 0; i < n - 1; i++)
// {
//     if ((arr[i] > 0 && arr[i + 1] > 0) || (arr[i] < 0 && arr[i + 1] < 0))
//     {
//         name = true;
//         break;
//     }
// }
// Console.WriteLine(name ? "YES" : "NO");


// .5
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i = 0; i < a; i++)
// {
//    arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for(int i = 0; i < a; i++)
// {
//     for(int j = i + 1; j < a; j++)
//        {
//              if(arr[i] == arr[j])
//                {
//                   Console.Write(arr[j]+ " " );
//                }
//        }
// }


// .6
// int n = Convert.ToInt32(Console.ReadLine());     
//         string satr = Console.ReadLine();
//         string[] a = satr.Split();
//         int cnt = 0;
//         for (int i = 1; i < n - 1; i++)
//         {
//             int chap = Convert.ToInt32(a[i - 1]);
//             int bayn = Convert.ToInt32(a[i]);
//             int rost = Convert.ToInt32(a[i + 1]);
//             if (bayn > chap && bayn > rost)
//             {
//                 cnt++;
//             }
//         }
//         Console.WriteLine(cnt);


// int sum = 0;
// int cnt = 0;
// while (true)
// {
//     Console.WriteLine("Give a number:");
//     Console.Write("> ");
//     int i = Convert.ToInt32(Console.ReadLine());
//     if (i == 0)
//         break; 
//     sum += i;
//     cnt++;
// }
// Console.WriteLine("Sum of numbers: " + sum);
// Console.WriteLine("Count of numbers: " + cnt);


// .8
// int a, b, p=1, sum=0;
// a = Convert.ToInt32(Console.ReadLine());
// for(int i = a;i > 0; i/=10)
// {
//     b = i % 10;
//     sum += b;
//     p *= b;
// }
// System.Console.WriteLine(sum);
// System.Console.WriteLine(p);


// .9
// int a, rev = 0;
// a = Convert.ToInt32(Console.ReadLine());
// for(int i = a;i > 0;i/=10)
// {
//     rev = rev * 10 + i % 10;
// }
// System.Console.WriteLine(rev);


