//three dimension
using System;
class array
{
	static void Main()
	{
		int[,,]array=
		{
			{
				{40,60,80},
					{20,30,10}
			}
		};
		for(int i =0; i<array.GetLength(0);i++)
		{
			for(int j=0;j<array.GetLength(1);j++)
			{
				for(int k=0; k<array.GetLength(2);k++)
				{
					Console.WriteLine(array[i,j,k]);
				}
				Console.WriteLine(""); 
			}
		}
	}
}