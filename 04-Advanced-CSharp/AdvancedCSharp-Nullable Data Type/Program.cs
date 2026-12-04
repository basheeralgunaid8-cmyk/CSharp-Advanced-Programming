namespace AdvancedCSharp_Nullable_Data_Type
{        internal class Program
        {
            static void Main()
            {
                // Declare a nullable int using Nullable<T>
                Nullable<int> nullableInt1 = null;

                // Shorthand notation using int?
                int? nullableInt2 = null;

                // Check if the nullable ints have values
                if (nullableInt1.HasValue)
                {
                    Console.WriteLine("nullableInt1 has a value: " + nullableInt1.Value);
                }

                else
                {
                    Console.WriteLine("nullableInt1 is null.");
                }

                if (nullableInt2.HasValue)
                {
                    Console.WriteLine("nullableInt2 has a value: " + nullableInt2.Value);
                }

                else
                {
                    Console.WriteLine("nullableInt2 is null.");
                }

                // Using the null-coalescing operator
                int result = nullableInt2 ?? 0; //Use the value on the left; if it is null, use the value on the right
                Console.WriteLine("Using null-coalescing operator: " + result);


                // Using the null-conditional operator
                string stringValue = nullableInt2?.ToString();
                Console.WriteLine("String representation: " + (stringValue ?? "null"));

                //a nullable value tracks two things: whether it has a value,
                //and the value itself if present.It is not the same as choosing a special number such as - 1.

                int? personId = 25;

                if (personId != null)
                {
                    Console.WriteLine(personId.Value);
                }

                if (personId.HasValue)
                {
                    Console.WriteLine(personId.Value);
                }

                //A database column may contain SQL NULL.In ADO.NET, database nulls are represented by DBNull.Value, not C# null:

                //string? notes = reader["Notes"] == DBNull.Value
                //? null : (string)reader["Notes"];

                Console.ReadKey();


            }
        }
    }

    //Use nullable types when absence is a meaningful state: an optional appointment date, 
    //    notes that may not exist, or a test result that has not yet been recorded. 
    //    If a value is mandatory, keeping it non-nullable makes that requirement clearer.



