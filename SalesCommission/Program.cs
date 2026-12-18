// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

// ========== CALCULATIONS ==========
decimal netSales = grossSales - returnedProducts;

// ========== REPORT ==========
Console.WriteLine($"Employee Name: {employeeName}");
Console.WriteLine($"Net Sales: {netSales:N2} EGP");

decimal targetAchievement = netSales / monthlyTarget * 100;

decimal commissionRate = 0m;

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

decimal originalCommission = netSales * commissionRate;

Console.WriteLine($"Target Achievement: {targetAchievement:N2}%");
Console.WriteLine($"Commission Rate: {commissionRate * 100:0}%");
Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");