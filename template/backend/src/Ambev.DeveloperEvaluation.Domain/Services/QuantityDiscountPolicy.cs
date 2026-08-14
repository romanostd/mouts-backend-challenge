using Ambev.DeveloperEvaluation.Domain.Exceptions;

namespace Ambev.DeveloperEvaluation.Domain.Services;

public static class QuantityDiscountPolicy
{
    public const int MinQuantityForDiscount = 4;
    public const int QuantityForTwentyPercent = 10;
    public const int MaxQuantity = 20;
    public const decimal TenPercent = 0.10m;
    public const decimal TwentyPercent = 0.20m;

    public static decimal Calculate(int quantity)
    {
        if (quantity < 1)
            throw new DomainException("Quantity must be at least 1");

        if (quantity > MaxQuantity)
            throw new DomainException($"It is not possible to sell more than {MaxQuantity} identical items");

        if (quantity >= QuantityForTwentyPercent)
            return TwentyPercent;

        if (quantity >= MinQuantityForDiscount)
            return TenPercent;

        return 0m;
    }
}
