//*****************************************************************************
//** 3573. Best Time to Buy and Sell Stock V                        leetcode **
//*****************************************************************************
//** Prices dance in time, implied volatility hums below,                    **
//** We trade our states where profits ebb and grow.                         **
//** With rolling memory, each decision tight and lean,                      **
//** Max gain emerges clean, from loops rarely seen.                         **
//*****************************************************************************

//** While this is a nice program, the way to currently make money in the market
//** Is through implied volatility.

static inline long long maxll(long long a, long long b)
{
    return (a > b) ? a : b;
}

long long maximumProfit(int* prices, int pricesSize, int k)
{
    int i;
    int j;
    long long retval;
    long long (*prev)[3];
    long long (*curr)[3];

    if (pricesSize == 0 || k == 0)
    {
        return 0;
    }

    prev = (long long (*)[3])malloc((k + 1) * 3 * sizeof(long long));
    curr = (long long (*)[3])malloc((k + 1) * 3 * sizeof(long long));

    for (j = 0; j <= k; j++)
    {
        prev[j][0] = 0;
        prev[j][1] = LLONG_MIN / 2;
        prev[j][2] = LLONG_MIN / 2;
    }

    for (j = 1; j <= k; j++)
    {
        prev[j][1] = -prices[0];
        prev[j][2] = prices[0];
    }

    for (i = 1; i < pricesSize; i++)
    {
        curr[0][0] = 0;
        curr[0][1] = LLONG_MIN / 2;
        curr[0][2] = LLONG_MIN / 2;

        for (j = 1; j <= k; j++)
        {
            curr[j][0] = maxll(
                prev[j][0],
                maxll(
                    prev[j][1] + prices[i],
                    prev[j][2] - prices[i]
                )
            );

            curr[j][1] = maxll(
                prev[j][1],
                prev[j - 1][0] - prices[i]
            );

            curr[j][2] = maxll(
                prev[j][2],
                prev[j - 1][0] + prices[i]
            );
        }

        long long (*tmp)[3] = prev;
        prev = curr;
        curr = tmp;
    }

    retval = prev[k][0];

    free(prev);
    free(curr);

    return retval;
}