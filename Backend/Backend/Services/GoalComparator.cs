using Backend.DTO;
using Backend.Models;

namespace Backend.Services;

internal static class GoalComparator
{
    public static GoalResults CompareTargets(Nutrition total, NutritionTargets targets) => new(
        GetGoalStatus(total.Calories, targets.Calories),
        GetGoalStatus(total.Protein, targets.Protein),
        GetGoalStatus(total.Carbohydrates, targets.Carbohydrates),
        GetGoalStatus(total.Fat, targets.Fat));

    private static GoalResult GetGoalStatus(decimal actual, decimal? target)
    {
        if (target is null) return new(actual, null, "NotSet");
        var status = actual < target * 0.95m ? "Under" : actual > target * 1.05m ? "Over" : "Met";
        return new(actual, target, status);
    }
}
