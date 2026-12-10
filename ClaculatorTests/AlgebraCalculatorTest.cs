using Calculator;
using static System.Math;


namespace ClaculatorTests;

[TestClass]
public sealed class AlgebraCalculatorTest
{
    [TestMethod]
    public void AlgebraCalculatorTestWhenEmpty()
    {
        // Arrange
        string input = "";

        // Act
        double result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(0, result);
    }


    [TestMethod]
    [DataRow("1+1", 2.0)]
    [DataRow("1+50+9", 60.0)]
    [DataRow("1+5+5+1+1", 13.0)]
    [DataRow("100+5+5+1+1", 112.0)]
    public void AlebraCalcualtorOnlyAdditionsTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5-1", 4.0)]
    [DataRow("9-5-1", 3.0)]
    [DataRow("10-2-3", 5.0)]
    [DataRow("20-5-50-5", -40.0)]
    [DataRow("-5-8", -13.0)]
    [DataRow("-12-7-3", -22.0)]
    [DataRow("-45-123", -168.0)]
    [DataRow("-678-91-4", -773.0)]
    [DataRow("-1234-56", -1290.0)]
    [DataRow("-9-876-54-3", -942.0)]
    [DataRow("-123-456-789", -1368.0)]
    [DataRow("-2345-678-91", -3114.0)]
    [DataRow("-4567-89-123-4", -4783.0)]
    [DataRow("-9876-543-21-8-5", -10453.0)]
    [DataRow("-12345-6789", -19134.0)]
    [DataRow("-23456-789-123", -24368.0)]
    [DataRow("-34567-1234-56-7", -35864.0)]
    [DataRow("-45678-9123-456-78", -55335.0)]
    [DataRow("-56789-1234-567-89-6", -58685.0)]
    [DataRow("-6789-12345-678-9-12", -19833.0)]
    [DataRow("-78901-234-56", -79191.0)]
    [DataRow("-87654-1234-567-89", -89544.0)]
    [DataRow("-98765-432-10-8-3", -99218.0)]
    [DataRow("-54321-12345-6789-234-56", -73745.0)]

    public void AlgebraCalculatorOnlySubtractionTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*3", 6.0)]
    [DataRow("200*3*4", 2400.0)]
    [DataRow("5*5*2", 50.0)]
    [DataRow("1*5*500*2", 5000.0)]
    [DataRow("200*344", 68800.0)]
    [DataRow("(-2)*3", -6.0)]
    [DataRow("20*(-3)", -60.0)]
    [DataRow("(-20)*3", -60.0)]
    [DataRow("(-20)*(-3)", 60.0)]
    [DataRow("(-2)*(-3)", 6.0)]
    [DataRow("(-2)*3*4", -24.0)]
    [DataRow("(-1)*5*(-5)*2*(-1)*(-1)", 50.0)]
    [DataRow("2*3*4*5*6*7", 5040.0)]
    [DataRow("(-12)*5*3*2*4*6", -8640.0)]
    [DataRow("25*(-4)*10*3*(-2)*5*2", 60000.0)]
    [DataRow("(-123)*2*3*4*5*6", -88560.0)]
    [DataRow("11*12*13*2*3*4*5", 205920.0)]
    [DataRow("(-5)*(-8)*12*(-3)*2*4*5*2", -115200.0)]
    [DataRow("100*(-2)*3*(-4)*5*6*(-1)*2", -144000.0)]
    public void AlgebraCalculatorMultiplicationTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("6/2", 3.0)]
    [DataRow("10/2", 5.0)]
    [DataRow("15/3", 5.0)]
    [DataRow("20/2/2", 5.0)]
    [DataRow("7/2", 3.5)]
    [DataRow("120/2/3/2/5/2", 1.0)]
    [DataRow("(-2400)/(-4)/3/2/5", 20.0)]
    [DataRow("10000/10/5/2/2/5", 10.0)]
    [DataRow("(-14400)/2/(-3)/4/5/2", 60.0)]
    [DataRow("72000/12/10/2/3/5", 20.0)]
    [DataRow("(-86400)/(-6)/4/5/3/2", 120.0)]
    [DataRow("99999/3/11/7/13", 33.299700)]
    [DataRow("10/3", 3.333333)]
    [DataRow("1/6", 0.166667)]
    [DataRow("100/7", 14.285714)]
    [DataRow("(-10)/3", -3.333333)]
    [DataRow("25/6/2", 2.083333)]
    [DataRow("1000/3/7", 47.619048)]
    [DataRow("(-100)/6/3", -5.555556)]
    [DataRow("999/11/7", 12.974026)]
    [DataRow("12345/7/3", 587.857143)]
    [DataRow("1/3/3/3", 0.037037)]
    public void AlgebraCalculatorDivisionOnlyTest(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, Round(actualResult, 6));
    }

    [TestMethod]
    [DataRow("2+1*5", 7.0)]
    [DataRow("10-2*3", 4.0)]
    [DataRow("2+3*4-5", 9.0)]
    [DataRow("20/5+3", 7.0)]
    [DataRow("20-12/4", 17.0)]
    [DataRow("2*3+4*5", 26.0)]
    [DataRow("24/4*2", 12.0)]
    [DataRow("24/4/2", 3.0)]
    [DataRow("10-2+3", 11.0)]
    [DataRow("20/5*2+3", 11.0)]
    [DataRow("2+3*4/2-1", 7.0)]
    [DataRow("100-5*6+20/4", 75.0)]
    [DataRow("8*3/4+5*2", 16.0)]
    [DataRow("50/2-3*4+6", 19.0)]
    [DataRow("4*5+18/3-7*2", 12.0)]
    [DataRow("120+50*30-400/20+15*4-80+600/10", 1640.0)]
    [DataRow("5000/25+120*15-300+450/9*2-100", 1700.0)]
    [DataRow("250*4-1200/6+350*2-500/5+75", 1475.0)]
    [DataRow("10000-250*12+3600/30-450+80*5-200/4", 7020.0)]
    [DataRow("750/5+1200*3-450/9+800-150*4+60", 3960.0)]
    [DataRow("25000/50+350*20-1200/4+500-75*8+900/3", 7400.0)]
    [DataRow("450*12-3600/8+2500-150*6+800/4-300", 6450.0)]
    [DataRow("15000/30+250*40-6000/20+750-125*4+900/6", 10600.0)]
    [DataRow("800*15-12000/40+350*6-900/3+1200-500/5", 14600.0)]
    [DataRow("50000/100+125*32-2400/12+600-80*5+1500/10", 4650.0)]
    [DataRow("900*25-15000/50+450*8-1200/6+3000-750/5", 28450.0)]
    [DataRow("100000/200+450*15-3600/9+800-250*4+1200/8", 6800.0)]
    [DataRow("3500/7+250*18-900/3+450*2-1200/4+600", 5900.0)]
    [DataRow("75000/150-350*12+5000/25+900*3-450/5+1200", 310.0)]
    [DataRow("1250*8-24000/60+350*12-1800/9+5000-750*2+600/3", 17300.0)]
    public void AlgebraCalculatorSimpleOrderOfOperationsTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*(1+5)", 30.0)]
    [DataRow("5*(1+5+0)", 30.0)]
    [DataRow("15/(1+2)", 5.0)]
    [DataRow("20/(2/2)", 20.0)]
    [DataRow("7/(1*2)", 3.5)]
    [DataRow("5*(2+3)*(4-1)", 75.0)]
    [DataRow("120/(2+4)+5*(3+7)-8", 62.0)]
    [DataRow("(10+5)*(8-3)/(2+3)", 15.0)]
    [DataRow("200/(5*(2+3))+4*(6-2)", 24.0)]
    [DataRow("(20+10)/(3+2)+5*(8-4)-6", 20.0)]
    public void AlgebraCalculatorRoundBracketsSimpleTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("2*(1+5*(1+2))", 32.0)]
    [DataRow("5*(1+4)+3*(4-4)", 25.0)]
    [DataRow("5*(1+4+3*(4-4))", 25.0)]
    [DataRow("25*(10-15)", -125.0)]
    [DataRow("120*(5-8)", -360.0)]
    [DataRow("15*(20-30)+5", -145.0)]
    [DataRow("100*(2-5*(3-5))", 1200)]
    [DataRow("120*(10-15*(2-4))", 4800.0)]
    [DataRow("50*(20-30)+10*(5-15)", -600.0)]
    [DataRow("200*(10-15)+50*(20-25)", -1250)]
    [DataRow("15*(10+20*(5-8))", -750.0)]
    [DataRow("100*(20-30*(2-5))", 11000.0)]
    [DataRow("25*(10-20*(5-8))", 1750.0)]
    [DataRow("150*(10-20)+25*(5-15)", -1750.0)]
    [DataRow("200*(5-10*(3-7))", 9000.0)]
    [DataRow("75*(10-20)+125*(5-10)", -1375.0)]
    [DataRow("300*(10-15*(2-3))", 7500.0)]
    [DataRow("125*(10-20*(3-5))", 6250.0)]
    [DataRow("20*(10-30)+15*(40-50)+25*(60-70)", -800)]
    [DataRow("100*(20-30)+50*(40-60)+25*(10-20)", -2250)]
    [DataRow("20*(10-30*(40-50))+15*(60-80)", 5900)]
    [DataRow("50*(20-40*(10-20))+30*(50-70)", 20400)]
    [DataRow("100*(10-20)+50*(30-40)+25*(50-60)", -1750)]
    [DataRow("20*(10-30)+30*(40-60)+40*(70-90)+50*(100-120)", -2800.0)]
    [DataRow("100*(20-30)+200*(40-50)+150*(60-70)", -4500.0)]
    [DataRow("25*(10-20*(30-40))+50*(60-80)", 4250)]
    [DataRow("100*(10-20*(30-40))+50*(60-70)", 20500)]
    [DataRow("20*(30-50)+40*(60-80)+60*(90-110)+80*(120-140)", -4000.0)]
    [DataRow("150*(10-20)+125*(30-40)+100*(50-60)+75*(70-80)", -4500.0)]
    [DataRow("20*(10-30*(40-50*(60-70)))", -323800)]
    [DataRow("100*(20-30*(40-50*(60-70)))", -1618000.0)]
    [DataRow("25*(10-20)+30*(40-50)+35*(60-70)+40*(80-90)", -1300)]
    [DataRow("200*(10-20)+150*(30-40)+100*(50-60)", -4500.0)]
    [DataRow("(((-50*50)+(120*30))-((200-500)*(40+60))+((1000-2000)*(30-50)))", 51100)]
    [DataRow("(((-150*20)+((300-800)*(50+25)))-((1000-2000)*(30-10))+((500-900)*(20-40)))", -12500.0)]
    [DataRow("((((-100*100)+(250*40))-((500-1000)*(20+30)))+(((200-500)*(10+20))-((3000-4000)*(5-10))))", 11000.0)]
    [DataRow("((((-500*20)-((1000-2000)*(30+40)))+((1500-2500)*(10-20)))-(((300-800)*(40+50))+((2000-3000)*(5+10))))", 130000.0)]
    [DataRow("((((-250*40)+((100-500)*(20+30)))-((2000-3000)*(10-20)))+(((500-1000)*(30+40))-((4000-5000)*(2+3))))", -70000.0)]
    public void AlgebraCalculatorRoundBracketsAdvancedTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }


    [TestMethod]
    [DataRow("((((-500*20)+(1000/10))-((300-800)*(40+20))+((6000/30)-(200*10))))", 18300.0)]
    [DataRow("((((-1500/10)*20)-((500-1000)*(30+40))+((8000/20)-(300*15))))", 27900.0)]
    [DataRow("((((-250*40)+((900/30)*(20-50)))-((2000-3000)*(100/10))+((6000/20)-(500*5))))", -3100.0)]
    [DataRow("((((-4000/20)-(150*30))+((1000-3000)*(50/10))-((8000/40)*(20-30))))", -12700.0)]
    [DataRow("((((-600*15)+((4000/20)*(30-50)))-((500-1500)*(60/10))+((9000/30)-(200*25))))", -11700.0)]
    [DataRow("((((-8000/40)*(20+10))+((500-2000)*(40/10))-((300*20)+(6000/30))))", -18200.0)]
    [DataRow("((((-300*50)-((7000/70)*(40-60)))+((2000-5000)*(30/10))-((9000/30)*(10-20))))", -19000.0)]
    [DataRow("((((-500*20)+(1000/10)-((300-800)*(40+20))+((6000/30)-(200*10)))*2)+((900-1200)*(50/10))-((4000/20)+(300*5)))", 33400.0)]
    [DataRow("((((-1500/10)*20)-((500-1000)*(30+40))+((8000/20)-(300*15)))*2+((600-900)*(40/10))-((2000/20)*(30-50)))", 56600.0)]
    [DataRow("((((-250*40)+((900/30)*(20-50))-((2000-3000)*(100/10))+((6000/20)-(500*5)))*2)-((700-1200)*(60/10))+((8000/40)*(30-50)))", -7200.0)]
    [DataRow("((((-4000/20)-(150*30))+((1000-3000)*(50/10))-((8000/40)*(20-30)))*2+((5000/25)-(300*10))-((900-1500)*(80/10)))", -23400.0)]
    [DataRow("((((-600*15)+((4000/20)*(30-50))-((500-1500)*(60/10))+((9000/30)-(200*25)))*2)+((3000/30)*(40-60))-((700-1700)*(50/10)))", -20400.0)]
    [DataRow("((((-8000/40)*(20+10))+((500-2000)*(40/10))-((300*20)+(6000/30)))*2+((9000/30)-(400*15))-((1000-3000)*(60/20)))", -36100.0)]
    [DataRow("((((-300*50)-((7000/70)*(40-60))+((2000-5000)*(30/10))-((9000/30)*(10-20)))*2)+((6000/20)*(30-50))-((400-1400)*(70/10)))", -37000.0)]
    [DataRow("((((-5000/25)+((800-1800)*(50/10))-((400*20)-(6000/30))+((9000/90)*(30-50)))*2)-((2000-4000)*(80/20))+((7000/70)*(60-90)))", -25000.0)]
    [DataRow("((((-200*40)+((6000/30)*(10-30))-((1000-4000)*(80/10))+((5000/25)-(300*10)))*2)+((9000/30)*(20-40))-((500-1500)*(90/10)))", 21400.0)]
    [DataRow("((((-9000/30)-(250*20)+((3000-7000)*(60/20))-((8000/40)*(50-70)))*2)+((6000/30)*(40-60))-((2000-5000)*(100/20)))", -15600.0)]
    public void AlgebraCalculatorAdvancedTestsWithAllOperations(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5*-2", -10.0)]
    [DataRow("5*5*(-3)", -75.0)]
    [DataRow("2+3-(98-10)*2", -171.0)]
    public void AlgebraCalculatorSpecialTests(string input, double expectedResult)
    {
        // Arrange

        // Act
        double actualResult = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(expectedResult, actualResult);
    }

    [TestMethod]
    [DataRow("5+10/0")]
    [DataRow("10/0+5")]
    public void DevideByZeroExceptionTest(string input)
    {
        // Arrange

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => AlgebraCalculator.Calculate(input));
    }

    [TestMethod]
    [DataRow("10/0")]
    [DataRow("10/(0)")]
    public void DevideByZeroInfinityTest(string input)
    {
        // Act
        double result = AlgebraCalculator.Calculate(input);

        // Assert
        Assert.AreEqual(double.PositiveInfinity, result);
    }
}
