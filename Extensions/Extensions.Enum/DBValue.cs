//-----------------------------------------------------------------------------
// © Purrleo
//-----------------------------------------------------------------------------
using System;

namespace Purrleo.Extensions.Enum
{
	/// <summary>
	/// Implements functionality to map enums to database values.
	/// </summary>
	[AttributeUsage(AttributeTargets.Field, Inherited = false, AllowMultiple = false)]
	public class DBValue : Attribute
	{

		#region constructors

		/// <summary>
		/// Initialize a new instance of the Value attribute class.
		/// </summary>
		/// <param name="valueC">ValueC</param>
		public DBValue(string valueC)
		{
			ValueC = valueC;
			DBValueType = DBValueType.Char;
		}

		/// <summary>
		/// Initialize a new instance of the Value attribute class.
		/// </summary>
		/// <param name="valueD">ValueD</param>
		public DBValue(DateTime valueD)
		{
			ValueD = valueD;
			DBValueType = DBValueType.DateTime;
		}

		/// <summary>
		/// Initialize a new instance of the Value attribute class.
		/// </summary>
		/// <param name="valueI">ValueI</param>
		public DBValue(int valueI)
		{
			ValueI = valueI;
			DBValueType = DBValueType.Integer;
		}

		/// <summary>
		/// Initialize a new instance of the Value attribute class.
		/// </summary>
		/// <param name="valueN">ValueN</param>
		public DBValue(decimal valueN)
		{
			ValueN = valueN;
			DBValueType = DBValueType.Number;
		}

		#endregion

		#region members

		/// <summary>
		/// Gets or sets the DBValueType.
		/// </summary>
		internal DBValueType DBValueType { get; private set; }

		/// <summary>
		/// Gets the Value.
		/// </summary>
		public object Value
		{
			get
			{
				switch (DBValueType)
				{
					case DBValueType.Char:
						return ValueC!;
					case DBValueType.DateTime:
						return ValueD!;
					case DBValueType.Integer:
						return ValueI!;
					case DBValueType.Number:
						return ValueN!;
				}
				throw new NotImplementedException();
			}
		}

		/// <summary>
		/// Gets the ValueC.
		/// </summary>
		public string? ValueC { get; }

		/// <summary>
		/// Gets the ValueD.
		/// </summary>
		public DateTime ValueD { get; }

		/// <summary>
		/// Gets the ValueI.
		/// </summary>
		public int? ValueI { get; }

		/// <summary>
		/// Gets the ValueN.
		/// </summary>
		public decimal? ValueN { get; }

		#endregion

	}
}