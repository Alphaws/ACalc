namespace ACalc.Models
{
    public enum CalculatorMode
    {
        Basic,        // Alap számológép
        Scientific,   // Tudományos / Speciális (sin, cos, tan, gyök, hatvány, log, pi)
        Financial,    // Pénzügyi (ÁFA +, ÁFA -, Kamat, Margó, Jatt/Borravaló)
        Programmer    // Programozói (HEX, DEC, OCT, BIN, AND, OR, XOR, NOT, Bit-shift)
    }

    public enum Operation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Power,
        Modulus,
        Result
    }
}
