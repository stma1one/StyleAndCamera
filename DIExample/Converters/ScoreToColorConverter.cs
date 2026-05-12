using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIExample.Converters
{
	public class ScoreToColorConverter : IValueConverter
	{
		public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			int threshold = 0;
			if (parameter!=null)
			{
				threshold = int.Parse(parameter.ToString());
				if (value is int score)
					return score >= threshold ? Colors.Green : Colors.Red;


			}

			/*
			//if(value is int)
			// int Score = (int) value
			if (value is int score)
			{
				// return score>=60?Colors.Green:Colors.Red;

				if (score >= 160)
					return Colors.Green;
				else
					return Colors.Red;
			}
			*/
			return Colors.Transparent;
			    
		}

		public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
		{
			return null;
		}
	}
}
