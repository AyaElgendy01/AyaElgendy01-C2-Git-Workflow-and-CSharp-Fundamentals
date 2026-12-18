string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

bool isValid = true;
string errorMessage = "";

if (basicSalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

decimal netSales = 0m;
decimal targetAchievement = 0m;
decimal commissionRate = 0m;
decimal originalCommission = 0m;

if (isValid)
{
    netSales = grossSales - returnedProducts;
    targetAchievement = netSales / monthlyTarget * 100;

    if (targetAchievement < 50)
    {
        commissionRate = 0m;
    }
    else if (targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    originalCommission = netSales * commissionRate;

    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales:N0} EGP");
    Console.WriteLine($"Target Achievement: {targetAchievement:N2}%");
    Console.WriteLine($"Commission Rate: {commissionRate * 100:0}%");
    Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");
}
else
{
    Console.WriteLine(errorMessage);
}