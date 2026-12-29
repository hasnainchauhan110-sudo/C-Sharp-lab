//explicit conversiomn
using System;
namespace Unboxing_Conversion{
	class value_ref{
		static void Main(){
			string var="start";
			object ob=var;
			int i=(int)ob;//unboxing
			Console.WriteLine(var);
		}
	}
}
