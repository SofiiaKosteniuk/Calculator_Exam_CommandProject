using CalcClassBr;
using System.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
//int.MinValue = -2_147_483_648
//int.MaxValue =  2_147_483_647

namespace testing
{
    [TestClass]
    public class UnitTest1
    {
        private readonly string connectionString =
            "Server=DESKTOP-6POE8CE\\SQLEXPRESS;Database=CalcAnalyzerDB;Trusted_Connection=True;";

        [TestMethod]
        public void TestCorrectSubMethod()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(
                    "SELECT a, b, expected FROM SubTestsCorrect", connection);

                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    long a = Convert.ToInt64(reader["a"]);
                    long b = Convert.ToInt64(reader["b"]);
                    int expected = Convert.ToInt32(reader["expected"]);

                    int actual = CalcClass.Sub(a, b);

                    Assert.AreEqual(expected, actual,
                        $"Incorrect result for a={a}, b={b}");
                }
            }
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_ArgumentA_TooBig_Throws()
        {
            CalcClass.Sub((long)int.MaxValue + 1, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_ArgumentB_TooBig_Throws()
        {
            CalcClass.Sub(1, (long)int.MaxValue + 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_ArgumentA_TooSmall_Throws()
        {
            CalcClass.Sub((long)int.MinValue - 1, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_ArgumentB_TooSmall_Throws()
        {
            CalcClass.Sub(1, (long)int.MinValue - 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_Result_TooBig_Throws()
        {
            CalcClass.Sub((long)int.MaxValue, -1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_Result_TooBig_Throws_Inverted()
        {
            CalcClass.Sub(-2, (long)int.MaxValue);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_Result_TooSmall_Throws()
        {
            CalcClass.Sub((long)int.MinValue, 1);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentOutOfRangeException))]
        public void Sub_Result_TooSmall_Throws_Inverted()
        {
            CalcClass.Sub(1, (long)int.MinValue);
        }
    }
}