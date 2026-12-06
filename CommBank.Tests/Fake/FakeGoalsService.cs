using Microsoft.Extensions.Options;
using CommBank.Models;
using CommBank.Services;

namespace CommBank.Tests.Fake;

public class FakeGoalsService : IGoalsService
{
    List<Goal> _goals;
    Goal _goal;

    public FakeGoalsService(List<Goal> goals, Goal goal)
    {
        _goals = goals;
        _goal = goal;
    }

    public async Task<List<Goal>> GetAsync() =>
        await Task.FromResult(_goals);

    public Task<List<Goal>?> GetForUserAsync(string id)
{
    Console.WriteLine($"Requested UserId: {id}");

    foreach (var goal in _goals)
    {
        Console.WriteLine($"Goal: {goal.Name}, UserId: {goal.UserId}");
    }

    var result = _goals.Where(goal => goal.UserId == id).ToList();

    Console.WriteLine($"Number of matching goals: {result.Count}");

    return Task.FromResult<List<Goal>?>(result);
}
    public async Task<Goal?> GetAsync(string id) =>
        await Task.FromResult(_goal);

    public async Task CreateAsync(Goal newGoal) =>
        await Task.FromResult(true);

    public async Task UpdateAsync(string id, Goal updatedGoal) =>
        await Task.FromResult(true);

    public async Task RemoveAsync(string id) =>
        await Task.FromResult(true);
}