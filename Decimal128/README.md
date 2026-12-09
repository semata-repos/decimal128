This implements Decimal 128 in C# as specified here https://speleotrove.com/decimal

Only the following operations are implemented:

- Add
- Subtract
- Multiply
- Divide
- Divide-Integer
- Remainder
- Compare
- Quantize

For each operation there are 2 methods, on that takes a Context, one that uses the default Context.

ToString() is implemented as per the specification, and Parse() to create a Decimal128 from a string.

The special values NaN, sNaN, Inf and -Inf are implemented.

A Context supports the following rounding :

- Down
- HalfUp
- HalfEven
- Ceiling
- Floor
- HalfDown
- Up
- Up05

and reports the following conditions:

- Clamped
- ConversionSyntax
- DivisionByZero
- DivisionImpossible
- DivisionUndefined
- Inexact
- InvalidOperation
- Overflow
- Rounded
- Subnormal
- Underflow

The test program runs the relevant test cases, as specified at https://speleotrove.com/decimal, for operation.
Currently, the tests are all passed, the only difference being that an operand of "#" causes the ConversionSyntax,
,not the InvalidOperation, condition to be raised.




