using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace HelloWorld
{
	public class Program
	{
		public static void Main(string[] args)
		{
			int[] A  = { 2, 5, 7, 9, 12, 15, 18, 21};
			int key0 = 12;
		  int key1 = 10;
		  
		  Console.WriteLine(BinarySearch(A, key0));
		  Console.WriteLine(BinarySearch(A, key1));
    
		}
		
    public static string BinarySearch (int[] arr, int K) {
      int lower = 0;
      int upper = arr.Length - 1;
      int mid;
      string result;
      while (lower <= upper) {
       //The midpoint must be an integer variable 
       mid = (lower + upper) / 2;
      //Check the target value if equal the value in the mid 
      if (arr[mid] == K) {
        result = "successful";
          return result;
        }
        else {
          //Check  if the target value is less than mid value. And base on the result, do the suitable changing for upper or lower
          if ( K < arr[mid])
            upper  = mid -1;
          else 
            lower  = mid +1;
          }
      }// end loop
      result ="unsuccessful";
      return result; 
		}
	}
}