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

using System.Text;

namespace Semata.Decimal
{
    [System.Runtime.CompilerServices.InlineArray(Decimal128.SIGNIFICAND_SIZE)]
    public struct Significand
    {
        private uint element;
    }

    public enum Rounding
    {
        Down,
        HalfUp,
        HalfEven,
        Ceiling,
        Floor,
        HalfDown,
        Up,
        Up05
    };

    public struct Context
    {

        public Rounding Rounding {  get; set; }
        public bool Clamped { get; set; }
        public bool ConversionSyntax { get; set; }
        public bool DivisionByZero { get; set; }
        public bool DivisionImpossible { get; set; }
        public bool DivisionUndefined { get; set; }
        public bool Inexact { get; set; }
        public bool InvalidOperation { get; set; }
        public bool Overflow { get; set; }
        public bool Rounded { get; set; }
        public bool Subnormal { get; set; }
        public bool Underflow { get; set; }

        public void Clear()
        {
            Clamped = false;
            ConversionSyntax = false;
            DivisionByZero = false;
            DivisionImpossible = false;
            DivisionUndefined = false;
            Inexact = false;
            InvalidOperation = false;
            Overflow = false;
            Rounded = false;
            Subnormal = false;
            Underflow = false;
        }

        public Context() : this(Rounding.HalfEven)
        {
        }
        public Context(Rounding rounding)
        {
            Clear();
            this.Rounding = rounding;
        }
    }

    public struct Decimal128Accumulator
    {
        public const int ACCUMULATOR_SIZE = 8;

        [System.Runtime.CompilerServices.InlineArray(ACCUMULATOR_SIZE)]
        internal struct AccumulatorValue
        {
            private ulong element;
        };

        internal int size;
        internal static Decimal128Accumulator ACCUMULATOR_MAX;
        internal static Decimal128Accumulator SIGNIFICAND_MAX;
        internal static Decimal128Accumulator SIGNIFICAND_MAX_DIV_TEN;

        internal AccumulatorValue value;
 
        static Decimal128Accumulator()
        {
            ACCUMULATOR_MAX.value[0] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[1] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[2] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[3] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[4] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[5] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[6] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.value[7] = 0xFFFFFFFF;
            ACCUMULATOR_MAX.size = 8;
            ACCUMULATOR_MAX.DivideByTen();

            SIGNIFICAND_MAX.value[0] = 0xffffffff;
            SIGNIFICAND_MAX.value[1] = 0x378d8e63;
            SIGNIFICAND_MAX.value[2] = 0xbead87c0;
            SIGNIFICAND_MAX.value[3] = 0x0001ed09;
            SIGNIFICAND_MAX.size = 4;

            SIGNIFICAND_MAX_DIV_TEN.value[0] = 0xffffffff;
            SIGNIFICAND_MAX_DIV_TEN.value[1] = 0x38c15b09;
            SIGNIFICAND_MAX_DIV_TEN.value[2] = 0xc6448d93;
            SIGNIFICAND_MAX_DIV_TEN.value[3] = 0x0000314d;
            SIGNIFICAND_MAX_DIV_TEN.size = 4;
        }

        public Decimal128Accumulator()
        {

        }

        public ulong this[int index] => value[index];
        public bool IsZero => size == 0;

        public void Zero()
        {
            size = 0;
            for (int i = 0; i < ACCUMULATOR_SIZE; i++)
            {
                value[i] = 0;
            }
        }

        public void Load(ref Decimal128 d)
        {
            size = d.size;
            int i = 0;
            for (; i< d.size; i++)
            {
                value[i] = d.significand[i];
            }
            for (; i<ACCUMULATOR_SIZE; i++)
            {
                value[i] = 0;
            }
        }

        public void Store(ref Decimal128 d)
        {
            d.size = size;
            for (int i = 0; i < Decimal128.SIGNIFICAND_SIZE; i++)
            {
                d.significand[i] = (uint)value[i];
            }
        }

        public void Copy(ref Decimal128Accumulator source)
        {
            size = source.size;
            int i = 0;
            for (; i < source.size; i++)
            {
                value[i] = source.value[i];
            }
            for (; i < ACCUMULATOR_SIZE; i++)
            {
                value[i] = 0;
            }
        }


        public void AddUint(uint v)
        {
            int currentSize = size;
            size = 0;
            for (int i = 0; (v != 0 || i < currentSize) && i < 8; i++)
            {
                value[i] += v;
                v = (uint)(value[i] >> 32);
                value[i] &= 0xffffffff;
                if (value[i] != 0)
                {
                    size = i + 1;
                }
            }
        }

        public void Add(ref Decimal128Accumulator accumulator)
        {
            uint carry = 0;
            int currentSize = size > accumulator.size ? size : accumulator.size;
            size = 0;
            for (int i = 0; (carry != 0 || i < currentSize); i++)
            {
                value[i] += accumulator.value[i] + carry;
                carry = (uint)(value[i] >> 32);
                value[i] &= 0xffffffff;
                if (value[i] != 0)
                {
                    size = i + 1;
                }
            }
        }

        public void Subtract(ref Decimal128Accumulator accumulator)
        {
            uint carry = 0;
            int currentSize = size > accumulator.size ? size : accumulator.size;
            size = 0;
            for (int i = 0; (carry != 0 || i < currentSize); i++)
            {
                value[i] |= 0x100000000;
                value[i] -= accumulator.value[i] + carry;
                carry = (uint)((value[i] & 0x100000000) != 0 ? 0 : 1);
                value[i] &= 0xffffffff;
                if (value[i] != 0)
                {
                    size = i + 1;
                }
            }
        }

        public int Compare(ref Decimal128Accumulator accumulator)
        {
            int comparison = 0;
            if (size > accumulator.size)
            {
                comparison = 1;
            }
            else if (size < accumulator.size)
            {
                comparison = -1;
            }
            else
            {
                for (int i = size - 1; comparison == 0 && i >= 0; i--)
                {
                    comparison = value[i] > accumulator.value[i] ? 1 : value[i] == accumulator.value[i] ? 0 : -1;
                }
            }
            return comparison;
        }

        public void MultiplyByTen()
        {
            uint carry = 0;
            int currentSize = size;
            size = 0;
            for (int i = 0; (carry != 0 || i < currentSize); i++)
            {
                value[i] *= 10;
                value[i] += carry;
                carry = (uint)(value[i] >> 32);
                value[i] &= 0xffffffff;
                if (value[i] != 0)
                {
                    size = i + 1;
                }
            }
        }

        public (int, int) MultiplyByTen(int count, ref Decimal128Accumulator max)
        {
            int comparison = Compare(ref max);
            while (count > 0  && comparison <= 0)
            {
                MultiplyByTen();
                count--;
                comparison = Compare(ref max);
            }
            return (count, comparison);
        }

        public uint DivideByTen()
        {
            ulong remainder = 0;
            for (int i = size - 1; i >= 0; i--)
            {
                value[i] += (remainder << 32);
                remainder = value[i] % 10;
                value[i] /= 10;
            }
            while (size > 0 && value[size - 1] == 0)
            {
                size--;
            }
            return (uint)remainder;
        }

        public int CompareMaxSignificand()
        {
            return Compare(ref SIGNIFICAND_MAX);
        }

    }

    public enum Decimal128Type
    {
        Finite,
        Infinity,
        qNaN,
        sNaN
    }
    public struct Decimal128
    {
        public static Context Context;
        public const int PRECISION = 34;
        public const int EXPONENT_MAX = 6144;
        public const int EXPONENT_MIN = -6143;
        public const int EXPONENT_ADJUSTED_MAX = EXPONENT_MAX - (PRECISION - 1);
        public const int EXPONENT_TINY = (EXPONENT_MIN - (PRECISION - 1));
        public const int SIGNIFICAND_SIZE = 4;
        public const int MAX_EXPONENT_STRING = 2 + 4;
        public const int MAX_SIGNIFICAND_STRING = 2 + MAX_EXPONENT_STRING + PRECISION;
        public const int EXPONENT_BIAS = 6176;
        public const int EXPONENT_OFFSET = 17;
        public const uint EXPONENT_MASK = 0x7ffe0000;

        public const uint TYPE_FINITE = 0x0;
        public const uint TYPE_INFINITY = 0x78000000;
        public const uint TYPE_QNAN = 0x7c000000;
        public const uint TYPE_SNAN = 0x7e000000;
        static uint[] SIGNIFICAND_MASK = [0xffffffff, 0xffffffff, 0xffffffff, 0x0001ffff ];
        static uint[] VALUE_TYPE =
        [
            TYPE_FINITE,
            TYPE_INFINITY,
            TYPE_QNAN,
            TYPE_SNAN
        ];
        Decimal128Type type;
        internal uint sign;
        internal int exponent;
        internal int size;
        internal Significand significand;

        public Decimal128(uint sign, uint significand0, uint significand1, uint significand2, uint significand3, int exponent)
        {
            type = Decimal128Type.Finite;
            this.sign = sign;
            significand[0] = significand0;
            significand[1] = significand1;
            significand[2] = significand2;
            significand[3] = significand3;
            this.exponent = exponent;
            size = SIGNIFICAND_SIZE;
            while (size > 0 && significand[size - 1] == 0)
            {
                size -= 1;
            }
        }
        public Decimal128(uint v0, uint v1, uint v2, uint v3)
        {
            sign = v3 >> 31;
            exponent = 0;
            switch (v3 & TYPE_SNAN)
            {
                case TYPE_SNAN:
                    type = Decimal128Type.sNaN;
                    break;
                case TYPE_QNAN:
                    type = Decimal128Type.qNaN;
                    break;
                case TYPE_INFINITY:
                    type = Decimal128Type.Infinity;
                    break;
                default:
                    type = Decimal128Type.Finite;
                    exponent = (int)((v3 & EXPONENT_MASK) >> EXPONENT_OFFSET) - EXPONENT_BIAS;
                    break;
            }
            significand[0] = v0 & SIGNIFICAND_MASK[0];
            significand[1] = v1 & SIGNIFICAND_MASK[1];
            significand[2] = v2 & SIGNIFICAND_MASK[2];
            significand[3] = v3 & SIGNIFICAND_MASK[3];
            size = SIGNIFICAND_SIZE;
            while (size > 0 && significand[size - 1] == 0)
            {
                size -= 1;
            }
        }

        public void Get(ref uint v0, ref uint v1, ref uint v2, ref uint v3)
        {
            v0 = significand[0] & SIGNIFICAND_MASK[0];
            v1 = significand[1] & SIGNIFICAND_MASK[1];
            v2 = significand[2] & SIGNIFICAND_MASK[2];
            v3 = significand[3] & SIGNIFICAND_MASK[3];

            v3 |= (sign == 1 ? 0x80000000 : 0)
                  | VALUE_TYPE[(int)type]
                  | ((uint)((exponent + EXPONENT_BIAS)) << EXPONENT_OFFSET);
        }


        public Decimal128Type Type => type;
        public uint Sign => sign;
        public uint this[int index] => significand[index];

        public int Exponent => exponent;

        internal void ZeroSignificand()
        {
            for (int i = 0; i < SIGNIFICAND_SIZE; i++)
            {
                significand[i] = 0;
            }
        }

        internal void Zero()
        {
            sign = 0;
            exponent = 0;
            size = 0;
            ZeroSignificand();
        }

        internal void Copy(ref Decimal128 source)
        {
            type = source.type;
            sign = source.sign;
            exponent = source.exponent;
            size = source.size;
            for (int i = 0; i < SIGNIFICAND_SIZE; i++)
            {
                significand[i] = source.significand[i];
            }
        }

        int AdjustedExponent(ref Decimal128Accumulator accumulator)
        {
            int adjustedExponent = exponent;
            Decimal128Accumulator adjusted = new();
            uint remainder;
            adjusted.Copy(ref accumulator);
            while (adjusted.size > 1 || adjusted.value[0] > 9)
            {
                remainder = adjusted.DivideByTen();
                adjustedExponent++;
            }
            return adjustedExponent;
        }

        bool IsSubNormal(ref Decimal128Accumulator accumulator)
        {
            return exponent < EXPONENT_MIN
                   && !accumulator.IsZero
                   && AdjustedExponent(ref accumulator) < EXPONENT_MIN;
        }

        void Overflow(ref Context context)
        {
            switch (context.Rounding)
            {
                case Rounding.Down:
                case Rounding.Up05:
                    {
                        type = Decimal128Type.Finite;
                        exponent = EXPONENT_ADJUSTED_MAX;
                        context.Clamped = true;
                        Decimal128Accumulator.SIGNIFICAND_MAX.Store(ref this);
                    }
                    break;
                case Rounding.HalfUp:
                case Rounding.HalfEven:
                case Rounding.HalfDown:
                case Rounding.Up:
                    {
                        type = Decimal128Type.Infinity;
                        exponent = 0;
                        ZeroSignificand();
                    }
                    break;
                case Rounding.Ceiling:
                    {
                        if (Sign == 1)
                        {
                            sign = 0;
                            type = Decimal128Type.Infinity;
                            exponent = 0;
                            ZeroSignificand();
                        }
                        else
                        {
                            type = Decimal128Type.Finite;
                            exponent = EXPONENT_ADJUSTED_MAX;
                            context.Clamped = true;
                            Decimal128Accumulator.SIGNIFICAND_MAX.Store(ref this);
                        }
                    }
                    break;
                case Rounding.Floor:
                    {
                        if (sign == 0)
                        {
                            sign = 1;
                            type = Decimal128Type.Infinity;
                            exponent = 0;
                            ZeroSignificand();
                        }
                        else
                        {
                            type = Decimal128Type.Finite;
                            exponent = EXPONENT_ADJUSTED_MAX;
                            context.Clamped = true;
                            Decimal128Accumulator.SIGNIFICAND_MAX.Store(ref this);
                        }
                    }
                    break;
            }
            context.Overflow = true;
            context.Rounded = true;
            context.Inexact = true;
        }

        void UseRoundingRule(ref Context context
                             , ref Decimal128Accumulator accumulator
                             , uint remainder
                             , bool nonZeroRounding)
        {
            switch (context.Rounding)
            {
                case Rounding.Down:
                    break;
                case Rounding.HalfUp:
                    {
                        if (remainder >= 5)
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.HalfEven:
                    {
                        if (remainder > 5
                            || (remainder == 5 && nonZeroRounding)
                            || (remainder == 5 && (accumulator[0] & 0x1) == 1))
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.Ceiling:
                    {
                        if (sign == 0 && (remainder != 0 || nonZeroRounding))
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.Floor:
                    {
                        if (sign == 1 && (remainder != 0 || nonZeroRounding))
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.HalfDown:
                    {
                        if (remainder > 5
                            || (remainder == 5 && nonZeroRounding))
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.Up:
                    {
                        if (remainder != 0 || nonZeroRounding)
                        {
                            accumulator.AddUint(1);
                        }
                    }
                    break;
                case Rounding.Up05:
                    {
                        if (remainder != 0 || nonZeroRounding)
                        {
                            var lsd = accumulator.value[0] % 10;
                            if (lsd == 0 || lsd == 5)
                            {
                                accumulator.AddUint(1);
                            }
                        }
                    }
                    break;
            }
            if (accumulator.CompareMaxSignificand() > 0)
            {
                remainder = accumulator.DivideByTen();
                (exponent)++;
            }
        }

        void ApplyRounding(ref Context context
                           , ref Decimal128Accumulator accumulator
                           , uint remainder
                           , bool nonZeroRounding
                           , bool rounded
                           , bool subnormal)
        {
            UseRoundingRule(ref context, ref accumulator, remainder, nonZeroRounding);
            if (rounded && accumulator.IsZero && subnormal)
            {
                context.Clamped = true;
            }
            if (rounded)
            {
                context.Rounded = true;
            }
            if (subnormal)
            {
                context.Subnormal = true;
            }
            if (remainder > 0 || nonZeroRounding)
            {
                context.Inexact = true;
            }
        }


        void RoundResult(ref Context context
                         , ref Decimal128Accumulator accumulator
                         , uint remainder
                         , bool nonZeroRounding)
        {
            bool rounded = false;
            bool subnormal = IsSubNormal(ref accumulator);
            while (accumulator.CompareMaxSignificand() > 0)
            {
                rounded = true;
                if (remainder != 0)
                {
                    nonZeroRounding = true;
                }
                remainder = accumulator.DivideByTen();
                exponent++;
            }

            if (exponent < EXPONENT_TINY)
            {
                while (!accumulator.IsZero && exponent < EXPONENT_TINY)
                {
                    rounded = true;
                    if (remainder != 0)
                    {
                        nonZeroRounding = true;
                    }
                    remainder = accumulator.DivideByTen();
                    exponent++;
                }
                if (exponent < EXPONENT_TINY)
                {
                    exponent = EXPONENT_TINY;
                    context.Clamped = true;
                }
                if (remainder != 0 || nonZeroRounding)
                {
                    context.Underflow = true;
                }
            }

            ApplyRounding(ref context
                          , ref accumulator
                          , remainder
                          , nonZeroRounding
                          , rounded
                          , subnormal);

            if (exponent > EXPONENT_ADJUSTED_MAX)
            {
                int comparison = accumulator.Compare(ref Decimal128Accumulator.SIGNIFICAND_MAX_DIV_TEN);
                while (exponent > EXPONENT_ADJUSTED_MAX && comparison <= 0)
                {
                    accumulator.MultiplyByTen();
                    exponent--;
                    comparison = accumulator.Compare(ref Decimal128Accumulator.SIGNIFICAND_MAX_DIV_TEN);
                }
                if (exponent > EXPONENT_ADJUSTED_MAX)
                {
                    Overflow(ref context);
                }
                else
                {
                    context.Clamped = true;
                }
            }
        }

        static void AddFinite(ref Context context
                                    , ref Decimal128 a
                                    , ref Decimal128 b
                                    , uint b_sign
                                    , ref Decimal128 c)
        {
            Decimal128Accumulator largestExponent = new();
            Decimal128Accumulator smallestExponent = new();
            ref Decimal128Accumulator result = ref largestExponent;
            uint largestExponentSign;
            uint smallestExponentSign;
            int exponentAdjustment;
            int comparison = 0;
            if (a.exponent >= b.exponent)
            {
                largestExponent.Load(ref a);
                largestExponentSign = a.sign;
                smallestExponent.Load(ref b);
                smallestExponentSign = b_sign;
                exponentAdjustment = a.exponent - b.exponent;
                c.exponent = b.exponent;
            }
            else
            {
                largestExponent.Load(ref b);
                largestExponentSign = b_sign;
                smallestExponent.Load(ref a);
                smallestExponentSign = a.sign;
                exponentAdjustment = b.exponent - a.exponent;
                c.exponent = a.exponent;
            }
            int adjustmentRemaining = largestExponent.MultiplyByTen(exponentAdjustment
                                                                    , ref Decimal128Accumulator.ACCUMULATOR_MAX).Item1;
            c.exponent += adjustmentRemaining;
            if (largestExponentSign != smallestExponentSign)
            {
                comparison = largestExponent.Compare(ref smallestExponent);
                if (comparison > 0)
                {
                    largestExponent.Subtract(ref smallestExponent);
                    c.sign = largestExponentSign;
                }
                else if (comparison < 0)
                {
                    smallestExponent.Subtract(ref largestExponent);
                    result = ref smallestExponent;
                    c.sign = smallestExponentSign;
                }
                else
                {
                    largestExponent.Zero();
                    if (context.Rounding == Rounding.Floor)
                    {
                        c.sign = 1;
                    }
                    else
                    {
                        c.sign = 0;
                    }
                }
            }
            else
            {
                largestExponent.Add(ref smallestExponent);
                c.sign = largestExponentSign;
            }
            c.type = Decimal128Type.Finite;
            c.RoundResult(ref context, ref result, 0, false);
            result.Store(ref c);
        }

        public static void MultiplyFinite(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            ulong carry = 0;
            ulong a64;
            ulong b64;
            ulong c64;
            Decimal128Accumulator accumulator = new();

            accumulator.Zero();
            if (a.size > 0 && b.size > 0)
            {
                for (int i = 0; i < a.size + b.size; i++)
                {
                    accumulator.value[i] = carry;
                    carry = 0;
                    for (int j = 0; j < a.size; j++)
                    {
                        for (int k = 0; k < b.size; k++)
                        {
                            if (j + k == i)
                            {
                                a64 = a.significand[j];
                                b64 = b.significand[k];
                                c64 = a64 * b64;
                                carry += c64 >> 32;
                                accumulator.value[i] += c64 & 0xffffffff;
                            }
                        }
                    }
                    carry += accumulator.value[i] >> 32;
                    accumulator.value[i] &= 0xffffffff;
                    if (accumulator.value[i] != 0)
                    {
                        accumulator.size = i + 1;
                    }
                }
            }
            c.type = Decimal128Type.Finite;
            c.sign = a.sign ^ b.sign;
            c.exponent = a.exponent + b.exponent;
            c.RoundResult(ref context, ref accumulator, 0, false);
            accumulator.Store(ref c);
        }

        enum DivisonType
        {
            Divide,
            DivideInteger,
            Remainder           
        }

        static void  DivideFinite(ref Context context
                                 , ref Decimal128 a
                                 , ref Decimal128 b
                                 , ref Decimal128 c
                                 , DivisonType divisionType)
        {
            Decimal128Accumulator dividend = new();
            Decimal128Accumulator divisor = new();
            Decimal128Accumulator divisorCopy = new();
            Decimal128Accumulator accumulator = new();
            int adjust = 0;
            int remainderExponent = a.Exponent;

            dividend.Load(ref a);
            divisor.Load(ref b);
            accumulator.Zero();

            if (divisor.size == 0)
            {
                uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                c.Zero();
                if (dividend.size == 0)
                {
                    c.type = Decimal128Type.qNaN;
                    c.sign = 0;
                    context.DivisionUndefined = true;
                }
                else
                {
                    if (divisionType == DivisonType.Remainder)
                    {
                        c.type = Decimal128Type.qNaN;
                        c.sign = 0;
                        context.InvalidOperation = true;
                    }
                    else
                    {
                        c.type = Decimal128Type.Infinity;
                        c.sign = sign;
                        context.DivisionByZero = true;
                    }
                }
            }
            else
            {
                c.type = Decimal128Type.Finite;
                c.sign = a.sign ^ b.sign;
                c.exponent = a.exponent - b.exponent;
                if (!dividend.IsZero)
                {
                    while (dividend.Compare(ref divisor) < 0)
                    {
                        dividend.MultiplyByTen();
                        remainderExponent--;
                        adjust++;
                    }

                    divisorCopy.Copy(ref divisor);
                    divisor.MultiplyByTen();
                    while (dividend.Compare(ref divisor) >= 0)
                    {
                        adjust--;
                        divisorCopy.Copy(ref divisor);
                        divisor.MultiplyByTen();
                    }
                    divisor.Copy(ref divisorCopy);
                    if (divisionType == DivisonType.Divide
                        || c.exponent - adjust >= 0)
                    {
                        bool finished = false;
                        do
                        {
                            while (dividend.Compare(ref divisor) >= 0)
                            {
                                dividend.Subtract(ref divisor);
                                accumulator.AddUint(1);
                            }
                            finished = (divisionType != DivisonType.Divide
                                        && c.exponent - adjust <= 0)
                                       ||
                                        (dividend.value[3]
                                         + dividend.value[2]
                                         + dividend.value[1]
                                         + dividend.value[0] == 0
                                        && adjust >= 0)
                                       ||
                                         accumulator.Compare(ref Decimal128Accumulator.SIGNIFICAND_MAX) > 0;
                            if (!finished)
                            {
                                dividend.MultiplyByTen();
                                accumulator.MultiplyByTen();
                                adjust++;
                                remainderExponent--;
                            }
                        } while (!finished);
                    }
                }
                c.exponent -= adjust;
                if (divisionType == DivisonType.Divide)
                {
                    c.RoundResult(ref context, ref accumulator, 0, !dividend.IsZero);
                }
                else if (divisionType == DivisonType.DivideInteger
                         || divisionType == DivisonType.Remainder)
                {
                    if (accumulator.IsZero)
                    {
                        c.exponent = 0;
                    }
                    else
                    {
                        while (c.exponent > 0 && accumulator.Compare(ref Decimal128Accumulator.SIGNIFICAND_MAX) < 0)
                        {
                            accumulator.MultiplyByTen();
                            c.exponent--;
                        }
                        if (accumulator.Compare(ref Decimal128Accumulator.SIGNIFICAND_MAX) > 0)
                        {
                            accumulator.Zero();
                            c.type = Decimal128Type.qNaN;
                            c.sign = 0;
                            c.exponent = 0;
                            context.DivisionImpossible = true;
                        }
                    }
                    if (divisionType == DivisonType.Remainder && c.type == Decimal128Type.Finite)
                    {
                        uint roundingRemainder = 0;
                        bool nonZeroRounding = false;
                        int targetExponent = a.exponent > b.exponent ? b.exponent : a.exponent;
                        while (remainderExponent > targetExponent)
                        {
                            dividend.MultiplyByTen();
                            remainderExponent--;
                        }
                        while (remainderExponent < targetExponent)
                        {
                            if (roundingRemainder != 0)
                            {
                                nonZeroRounding = true;
                            }
                            roundingRemainder = dividend.DivideByTen();
                            remainderExponent++;
                        }
                        accumulator.Copy(ref dividend);
                        c.sign = a.sign;
                        c.exponent = remainderExponent;
                        c.RoundResult(ref context, ref accumulator, 0, roundingRemainder != 0 || nonZeroRounding);
                    }
                }
                accumulator.Store(ref c);
            }
        }
        public static void QuantizeFinite(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            Decimal128Accumulator accumulator = new();
            uint remainder = 0;
            bool nonZeroRounding = false;
            bool nan = false;
            bool rounded = false;

            accumulator.Load(ref a);
            if (accumulator.IsZero)
            {
                c.Copy(ref a);
                c.exponent = b.exponent;
            }
            else if (a.exponent > b.exponent)
            {
                if (accumulator.MultiplyByTen(a.exponent - b.exponent, ref Decimal128Accumulator.SIGNIFICAND_MAX).Item2 > 0)
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                    nan = true;
                }
            }
            else if (a.exponent < b.exponent)
            {
                int count = b.exponent - a.exponent;
                for (int i = 0; i < count; i++)
                {
                    rounded = true;
                    if (remainder != 0)
                    {
                        nonZeroRounding = true;
                    }
                    remainder = accumulator.DivideByTen();
                }
            }
            if (!nan)
            {
                c.type = a.type;
                c.sign = a.sign;
                c.exponent = b.exponent;
                c.ApplyRounding(ref context, ref accumulator, remainder, nonZeroRounding, rounded, false);
                context.Subnormal = c.IsSubNormal(ref accumulator);
                accumulator.Store(ref c);
            }
        }


        static bool CheckNaN(ref Context context
                             , ref Decimal128 a
                             , ref Decimal128 b
                             , ref Decimal128 c)
        {
            bool NaN = false;
            if (a.Type == Decimal128Type.sNaN || b.Type == Decimal128Type.sNaN)
            {
                context.InvalidOperation = true;
            }
            if (a.Type == Decimal128Type.sNaN|| (a.Type == Decimal128Type.qNaN && b.Type !=  Decimal128Type.sNaN))
            {
               c.Copy(ref a);
               c.type = Decimal128Type.qNaN;
               NaN = true;
            }
            else if (b.Type == Decimal128Type.sNaN || b.Type == Decimal128Type.qNaN)
            {
               c.Copy(ref b);
               c.type = Decimal128Type.qNaN;
               NaN = true;
            }

            return NaN;
        }

        static void AddWithSign(ref Context context
                                , ref Decimal128 a
                                , ref Decimal128 b
                                , uint b_sign
                                , ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if (a.Type == Decimal128Type.Infinity
                    && b.Type == Decimal128Type.Infinity
                    && a.Sign != b_sign)
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (a.Type == Decimal128Type.Infinity)
                {
                    c.Copy(ref a);
                }
                else if (b.Type == Decimal128Type.Infinity)
                {
                    c.Copy(ref b);
                    c.sign = b_sign;
                }
                else
                {
                    AddFinite(ref context, ref a, ref b, b_sign, ref c);
                }
            }
        }

        static uint ParseDiagnostic<T>(T t
                                       , int p
                                       , int end
                                       , Func<T, int, char> charAt) where T : notnull, allows ref struct
        {
            uint diagnostic = 0;

            while (p != end && charAt(t, p) >= '0' && charAt(t, p) <= '9')
            {
                diagnostic *= 10;
                diagnostic += (uint)(charAt(t, p) - '0');
                p++;
            }
            return diagnostic;
        }

        static void DiagnosticToString(uint diagnostic, StringBuilder s)
        {
            while (diagnostic > 0)
            {
                s.Insert(0, (char)((diagnostic % 10) + '0'));
                diagnostic /= 10;
            }
        }

        public static Decimal128 Parse<T>(ref Context context
                                          , T t
                                          , int length
                                          , Func<T, int, char> charAt
                                          , Func<T, int, int, string> subString) where T : notnull, allows ref struct
        {
            int esign = 1;
            int places = 0;
            int p = 0;
            int end = length;
            Decimal128Accumulator accumulator = new();
            Decimal128 d = new();

            d.Zero();
            accumulator.Zero();
            if (p != end && charAt(t, p) == '-')
            {
                d.sign = 1;
                p++;
            }
            else if (p != end && charAt(t, p) == '+')
            {
                p++;
            }
            if (p + 3 <= end && subString(t, p, 3) == "Inf")
            {
                d.type = Decimal128Type.Infinity;
            }
            else if (p + 3 <= end && subString(t, p, 3) == "NaN")
            {
                d.type = Decimal128Type.qNaN;
                p += 3;
                d.significand[0] = ParseDiagnostic(t, p, length, charAt);
            }
            else if (p + 4 <= end && subString(t, p, 4) == "sNaN")
            {
                d.type = Decimal128Type.sNaN;
                p += 4;
                d.significand[0] = ParseDiagnostic(t, p, length, charAt);
            }
            else
            {
                d.type = Decimal128Type.Finite;
                while (p != end && charAt(t, p) >= '0' && charAt(t, p) <= '9')
                {
                    accumulator.MultiplyByTen();
                    accumulator.AddUint((uint)(charAt(t, p++) - '0'));
                }
                if (p != end && charAt(t, p) == '.')
                {
                    p++;
                    while (p != end && charAt(t, p) >= '0' && charAt(t, p) <= '9')
                    {
                        accumulator.MultiplyByTen();
                        accumulator.AddUint((uint)(charAt(t, p++) - '0'));
                        places++;
                    }
                }
                if (p != end && (charAt(t, p) & 0x4f) == 'E')
                {
                    p++;
                    if (charAt(t, p) == '-')
                    {
                        esign = -1;
                        p++;
                    }
                    else if (charAt(t, p) == '+')
                    {
                        p++;
                    }
                    while (p != end && charAt(t, p) >= '0' && charAt(t, p) <= '9')
                    {
                        d.exponent *= 10;
                        d.exponent += charAt(t, p++) - '0';
                    }
                    d.exponent *= esign;
                }
                if (p != end)
                {
                    d.Zero();
                    d.type = Decimal128Type.qNaN;
                    context.ConversionSyntax = true;
                }
                accumulator.Store(ref d);
                d.exponent -= places;
            }
            return d;
        }

        public static Decimal128 Parse(ref Context context, ReadOnlySpan<byte> span)
        {
            return Parse<ReadOnlySpan<byte>>(ref context
                                             , span
                                             , span.Length
                                             , (ReadOnlySpan<byte> span, int i) => (char)span[i]
                                             , (ReadOnlySpan<byte> span, int i, int l) => span.Slice(i, l).ToString());
        }

        public static Decimal128 Parse(ref Context context, string s)
        {
            return Parse<string>(ref context
                                 , s
                                 , s.Length
                                 , (string s, int i) => s[i]
                                 , (string s, int i, int l) => s.Substring(i, l));
        }

        public override string ToString()
        {
            StringBuilder significandString = new();
            StringBuilder exponentString = new();
            Decimal128Accumulator accumulator = new();
            uint digit;

            if (type != Decimal128Type.Finite)
            {
                if (type == Decimal128Type.sNaN)
                {
                    DiagnosticToString(significand[0], significandString);
                    significandString.Insert(0, "sNaN");
                }
                else if (type == Decimal128Type.qNaN)
                {
                    DiagnosticToString(significand[0], significandString);
                    significandString.Insert(0, "NaN");
                }
                else if (type == Decimal128Type.Infinity)
                {
                    significandString.Insert(0, "Infinity");
                }
                if (sign == 1)
                {
                    significandString.Insert(0, '-');
                }
            }
            else
            {
                accumulator.Load(ref this);
                do
                {
                    digit = accumulator.DivideByTen();
                    significandString.Insert(0, (char)(digit + '0'));
                } while (accumulator.size != 0);
                int significandStringLength = significandString.Length;
                int adjustedExponent = exponent + significandStringLength - 1;
                if (exponent <= 0 && adjustedExponent >= -6)
                {
                    if (exponent < 0)
                    {
                        int absouluteExponent = -exponent;
                        while (significandStringLength <= absouluteExponent)
                        {
                            significandString.Insert(0, '0');
                            significandStringLength++;
                        }
                        int n = significandStringLength - absouluteExponent;
                        significandString.Insert(n, '.');
                        significandStringLength++;
                    }
                }
                else
                {
                    if (significandStringLength > 1)
                    {
                        significandString.Insert(1, '.');
                    }
                    bool expNeg = adjustedExponent < 0;
                    if (expNeg)
                    {
                        adjustedExponent = -adjustedExponent;
                    }
                    do
                    {
                        exponentString.Insert(0, (char)((adjustedExponent % 10) + '0'));
                        adjustedExponent /= 10;
                    } while (adjustedExponent != 0);
                    if (expNeg)
                    {
                        exponentString.Insert(0, '-');
                    }
                    else
                    {
                        exponentString.Insert(0, '+');
                    }
                    exponentString.Insert(0, 'E');
                }
                if (sign == 1)
                {
                    significandString.Insert(0, '-');
                }
            }
            return significandString.ToString() + exponentString;
        }

        public static void Add(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            AddWithSign(ref context, ref a, ref b, b.sign, ref c);
        }

        public static void Subtract(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            AddWithSign(ref context, ref a, ref b, (uint)(b.sign != 0 ? 0 : 1), ref c);
        }
        
        
        public static void Multiply(ref Context context
                                    , ref Decimal128 a
                                    , ref Decimal128 b
                                    , ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if ( (a.Type == Decimal128Type.Infinity
                      && b.Type == Decimal128Type.Finite 
                      && b.size == 0)
                    || (a.Type == Decimal128Type.Finite
                        && a.size == 0 
                        && b.Type == Decimal128Type.Infinity))
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (a.Type == Decimal128Type.Infinity
                         || b.Type == Decimal128Type.Infinity)
                {
                    uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                    c.Zero();
                    c.type = Decimal128Type.Infinity;
                    c.sign = sign;
                }
                else
                {
                    MultiplyFinite(ref context, ref a, ref b, ref c);
                }
            }
        }

        public static void Divide(ref Context context
                                  , ref Decimal128 a
                                  , ref Decimal128 b
                                  , ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if (a.Type == Decimal128Type.Infinity 
                    && b.Type == Decimal128Type.Infinity)
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (a.Type == Decimal128Type.Infinity)
                {
                    uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                    c.Zero();
                    c.type = Decimal128Type.Infinity;
                    c.sign = sign;
                }
                else if (b.Type == Decimal128Type.Infinity)
                {
                    uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                    c.Zero();
                    c.type = Decimal128Type.Finite;
                    c.sign = sign;
                    c.exponent = EXPONENT_TINY;
                    context.Clamped = true;
                }
                else
                {
                    DivideFinite(ref context, ref a, ref b, ref c, DivisonType.Divide);
                }
            }
        }

        public static void DivideInteger(ref Context context
                                         , ref Decimal128 a
                                         , ref Decimal128 b
                                         , ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if (a.Type == Decimal128Type.Infinity
                    && b.Type == Decimal128Type.Infinity)
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (a.Type == Decimal128Type.Infinity)
                {
                    uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                    c.Zero();
                    c.type = Decimal128Type.Infinity;
                    c.sign = sign;
                }
                else if (b.Type == Decimal128Type.Infinity)
                {
                    uint sign = (uint)(a.Sign == b.Sign ? 0 : 1);
                    c.Zero();
                    c.type = Decimal128Type.Finite;
                    c.sign = sign;
                    c.exponent = 0;
                }
                else
                {
                    DivideFinite(ref context, ref a, ref b, ref c, DivisonType.DivideInteger);
                }
            }
        }

        public static void Remainder(ref Context context
                                     , ref Decimal128 a
                                     , ref Decimal128 b
                                     , ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if (a.Type == Decimal128Type.Infinity)
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (b.Type == Decimal128Type.Infinity)
                {
                    c = a;
                }
                else
                {
                    DivideFinite(ref context, ref a, ref b, ref c, DivisonType.Remainder);
                }
            }
        }

        public static void Compare(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                int comparison = 0;
                if (a.type == Decimal128Type.Infinity && b.type == Decimal128Type.Infinity)
                {
                    comparison = (int)b.sign - (int)a.sign;
                }
                else if (a.type == Decimal128Type.Infinity)
                {
                    comparison = a.sign == 1 ? -1 : 1;
                }
                else if (b.type == Decimal128Type.Infinity)
                {
                    comparison = b.sign == 1 ? 1 : -1;
                }
                else if (a.size == 0 && b.size == 0)
                {
                    comparison = 0;
                }
                else if (a.sign != b.sign)
                {
                    comparison = a.sign == 1 ? -1 : 1;
                }
                else
                {
                    Decimal128 d = new();
                    Context localContext = new();

                    localContext.Clear();
                    localContext.Rounding = context.Rounding;
                    Subtract(ref localContext, ref a, ref b, ref d);
                    context.InvalidOperation = localContext.InvalidOperation;
                    comparison = (d.size == 0 ? 0 : d.sign == 1 ? -1 : 1);
                }
                c = new Decimal128((uint)(comparison == -1 ? 1 : 0), (uint)(comparison == 1 ? 1 : 0), 0, 0, 0, 0);

            }
}

        public static void Quantize(ref Context context, ref Decimal128 a, ref Decimal128 b, ref Decimal128 c)
        {
            if (!CheckNaN(ref context, ref a, ref b, ref c))
            {
                if ((a.Type == Decimal128Type.Infinity
                      && b.Type == Decimal128Type.Finite)
                    || (a.Type == Decimal128Type.Finite
                        && b.Type == Decimal128Type.Infinity))
                {
                    c.Zero();
                    c.type = Decimal128Type.qNaN;
                    context.InvalidOperation = true;
                }
                else if (a.Type == Decimal128Type.Infinity
                         || b.Type == Decimal128Type.Infinity)
                {
                    c.Copy(ref a);
                }
                else
                {
                    QuantizeFinite(ref context, ref a, ref b, ref c);
                }
            }
        }

        public static Decimal128 Add(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Add(ref Context, ref a, ref b, ref c);
            return c;
        }

        public static Decimal128 Subtract(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Subtract(ref Context, ref a, ref b, ref c);
            return c;
        }

        public static Decimal128 Multiply(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Multiply(ref Context, ref a, ref b, ref c);
            return c;
        }

        public static Decimal128 Divide(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Divide(ref Context, ref a, ref b, ref c);
            return c;
        }

        public static Decimal128 Compare(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Compare(ref Context, ref a, ref b, ref c);
            return c;
        }

        public static Decimal128 Quantize(ref Decimal128 a, ref Decimal128 b)
        {
            Decimal128 c = new Decimal128();
            Quantize(ref Context, ref a, ref b, ref c);
            return c;
        }

        public void operator +=(Decimal128 d)
        {
            Add(ref Context, ref this, ref d, ref this);
        }

        public static Decimal128 operator +(Decimal128 a, Decimal128 b)
        {
            return Add(ref a, ref b);
        }

        public void operator -=(Decimal128 d)
        {
            Subtract(ref Context, ref this, ref d, ref this);
        }

        public static Decimal128 operator -(Decimal128 a, Decimal128 b)
        {
            return Subtract(ref a, ref b);
        }
        public void operator *=(Decimal128 d)
        {
            Multiply(ref Context, ref this, ref d, ref this);
        }

        public static Decimal128 operator *(Decimal128 a, Decimal128 b)
        {
            return Multiply(ref a, ref b);
        }
        public void operator /=(Decimal128 d)
        {
            Divide(ref Context, ref this, ref d, ref this);
        }

        public static Decimal128 operator /(Decimal128 a, Decimal128 b)
        {
            return Divide(ref a, ref b);
        }
    }
}
