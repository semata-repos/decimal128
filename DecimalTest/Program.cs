//MIT License

//Copyright(c) 2026 Semata Ltd

//Permission is hereby granted, free of charge, to any person obtaining a copy
//of this software and associated documentation files (the "Software"), to deal
//in the Software without restriction, including without limitation the rights
//to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
//copies of the Software, and to permit persons to whom the Software is
//furnished to do so, subject to the following conditions:

//The above copyright notice and this permission notice shall be included in all
//copies or substantial portions of the Software.

//THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
//IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
//FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
//AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
//LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
//OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
//SOFTWARE.

using Semata.Decimal;

Decimal128.Context.Rounding = Rounding.HalfEven;
Decimal128 d1 = Decimal128.Parse(ref Decimal128.Context, "1.0");
Decimal128 d42 = Decimal128.Parse(ref Decimal128.Context, "42");
Decimal128 d43 = Decimal128.Add(ref d1, ref d42);
Console.WriteLine(d43);
Decimal128 d27 = new Decimal128(0, 27, 0, 0, 0, 0);
Console.WriteLine(d27);


var addTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqAdd.dectest");
Util.RunTests(addTests, "dqadd", "add", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Add(ref Decimal128.Context, ref a, ref b, ref c), "+");

var subractTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqSubtract.dectest");
Util.RunTests(subractTests, "dqsub", "subtract", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Subtract(ref Decimal128.Context, ref a, ref b, ref c), "-");

var multiplyTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqMultiply.dectest");
Util.RunTests(multiplyTests, "dqmul", "multiply", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Multiply(ref Decimal128.Context, ref a, ref b, ref c), "*");

var divideTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqDivide.dectest");
Util.RunTests(divideTests, "dqdiv", "divide", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Divide(ref Decimal128.Context, ref a, ref b, ref c), "/");

var divideIntTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqDivideInt.dectest");
Util.RunTests(divideIntTests, "dqdvi", "divideint", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.DivideInteger(ref Decimal128.Context, ref a, ref b, ref c), "/");

var remainderTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqRemainder.dectest");
Util.RunTests(remainderTests, "dqrem", "remainder", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Remainder(ref Decimal128.Context, ref a, ref b, ref c), "/");

var quantizeTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqQuantize.dectest");
Util.RunTests(quantizeTests, "dqqua", "quantize", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Quantize(ref Decimal128.Context, ref a, ref b, ref c), "q");

var compareTests = new StreamReader("C:\\DataStore\\Decimal128\\DecimalTest\\DecTest\\dectest\\dqCompare.dectest");
Util.RunTests(quantizeTests, "dqcom", "compare", (ref Decimal128 a, ref Decimal128 b, ref Decimal128 c) => Decimal128.Compare(ref Decimal128.Context, ref a, ref b, ref c), "==");

public delegate void TestDelegate(ref Decimal128 a, ref Decimal128 b, ref Decimal128 c);
class Util
{
    public static void RunTests(StreamReader testStream
                                , string testPrefix
                                , string testCommand
                                , TestDelegate test
                                , string op)
    {
        List<string> conditions = new() {
                                         "Clamped",
                                         "Division_by_zero",
                                         "Division_impossible",
                                         "Division_undefined",
                                         "Inexact",
                                         "Invalid_operation",
                                         "Overflow",
                                         "Rounded",
                                         "Subnormal",
                                         "Underflow"};

        List<string> conditionsExpected = new();
        List<string> conditionsRaised = new();
        Console.WriteLine("--------- " + testPrefix + " --------");
        while (!testStream.EndOfStream)
        {
            var line = testStream.ReadLine();
            if (line?.StartsWith("rounding:") ?? false)
            {
                var fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (fields[1] == "down")
                {
                    Console.WriteLine("--- down ---");
                    Decimal128.Context.Rounding = Rounding.Down;
                }
                else if (fields[1] == "half_up")
                {
                    Console.WriteLine("--- half_up ---\n");
                    Decimal128.Context.Rounding = Rounding.HalfUp;
                }
                else if (fields[1] == "half_even")
                {
                    Console.WriteLine("--- half_even ---\n");
                    Decimal128.Context.Rounding = Rounding.HalfEven;
                }
                else if (fields[1] == "ceiling")
                {
                    Decimal128.Context.Rounding = Rounding.Ceiling;
                    Console.WriteLine("--- ceiling ---\n");
                }
                else if (fields[1] == "floor")
                {
                    Console.WriteLine("--- floor ---\n");
                    Decimal128.Context.Rounding = Rounding.Floor;
                }
                else if (fields[1] == "half_down")
                {
                    Console.WriteLine("--- half_down ---\n");
                    Decimal128.Context.Rounding = Rounding.HalfDown;
                }
                else if (fields[1] == "up")
                {
                    Console.WriteLine("--- up ---\n");
                    Decimal128.Context.Rounding = Rounding.Up;
                }
                else if (fields[1] == "05up")
                {
                    Console.WriteLine("--- 05up ---\n");
                    Decimal128.Context.Rounding = Rounding.Up05;
                }
            }
            else if (line.StartsWith(testPrefix))
            {
                var fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var label = fields[0];
                if (label == "dqrem240")
                {
                    int abc = 1;
                }
                if (fields[1] == testCommand)
                {
                    try
                    {
                        var a_string = fields[2].Replace("'", "");
                        var b_string = fields[3].Replace("'", "");
                        var c_string = fields[5].Replace("'", "");
                        conditionsExpected.Clear();
                        for (int i = 6; i < fields.Length; i++)
                        {
                            if (conditions.Contains(fields[i]))
                            {
                                conditionsExpected.Add(fields[i]);
                            }
                        }
                        Decimal128.Context.Clear();
                        var a = Decimal128.Parse(ref Decimal128.Context, a_string);
                        var b = Decimal128.Parse(ref Decimal128.Context, b_string);
                        Decimal128 c = new();
                        test(ref a, ref b, ref c);
                        uint v0 = 0;
                        uint v1 = 0;
                        uint v2 = 0;
                        uint v3 = 0;
                        c.Get(ref v0, ref v1, ref v2, ref v3);
                        c = new Decimal128(v0, v1, v2, v3);
                        conditionsRaised.Clear();
                        if (Decimal128.Context.Clamped)
                        {
                            conditionsRaised.Add("Clamped");
                        }
                        if (Decimal128.Context.DivisionByZero)
                        {
                            conditionsRaised.Add("Division_by_zero");
                        }
                        if (Decimal128.Context.DivisionImpossible)
                        {
                            conditionsRaised.Add("Division_impossible");
                        }
                        if (Decimal128.Context.DivisionUndefined)
                        {
                            conditionsRaised.Add("Division_undefined");
                        }
                        if (Decimal128.Context.Inexact)
                        {
                            conditionsRaised.Add("Inexact");
                        }
                        if (Decimal128.Context.InvalidOperation)
                        {
                            conditionsRaised.Add("Invalid_operation");
                        }
                        if (Decimal128.Context.Overflow)
                        {
                            conditionsRaised.Add("Overflow");
                        }
                        if (Decimal128.Context.Rounded)
                        {
                            conditionsRaised.Add("Rounded");
                        }
                        if (Decimal128.Context.Subnormal)
                        {
                            conditionsRaised.Add("Subnormal");
                        }
                        if (Decimal128.Context.Underflow)
                        {
                            conditionsRaised.Add("Underflow");
                        }
                        string expectedConditions = "";
                        string raisedConditions = "";
                        foreach (var condition in conditionsExpected)
                        {
                            if (!conditionsRaised.Contains(condition))
                            {
                                expectedConditions += (expectedConditions.IsWhiteSpace() ? "" : " ") +  condition;
                            }
                        }
                        foreach (var condition in conditionsRaised)
                        {
                            if (!conditionsExpected.Contains(condition))
                            {
                                raisedConditions += (raisedConditions.IsWhiteSpace() ? "" : " ") + condition;
                            }
                        }
                        if (c_string != c.ToString()
                            || !expectedConditions.IsWhiteSpace()
                            || !raisedConditions.IsWhiteSpace())
                        {
                            Console.WriteLine(label 
                                              + " " + a_string
                                              + " " + op 
                                              + " " + b_string
                                              + " -> " + c_string
                                              + " " + expectedConditions
                                              + " != " + c
                                              + " " + raisedConditions);
                        }
                        else
                        {
                            //Console.WriteLine("Passed");
                        }

                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine("*** " + exception.Message + " *** " + line);
                    }

                }
            }
        }
    }
}