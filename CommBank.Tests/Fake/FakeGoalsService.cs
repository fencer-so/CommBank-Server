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

    public async Task<List<Goal>?> GetForUserAsync(string id) =>
        await Task.FromResult(_goals.Where(g => g.UserId == id).ToList());

    public async Task<Goal?> GetAsync(string id) =>
        await Task.FromResult(_goals.FirstOrDefault(g => g.Id == id));

    public async Task CreateAsync(Goal newGoal)
    {
        _goals.Add(newGoal);
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(string id, Goal updatedGoal)
    {
        var index = _goals.FindIndex(g => g.Id == id);
        if (index >= 0)
        {
            _goals[index] = updatedGoal;
        }
        if (_goal.Id == id)
        {
            _goal = updatedGoal;
        }
        await Task.CompletedTask;
    }

    public async Task RemoveAsync(string id)
    {
        _goals.RemoveAll(g => g.Id == id);
        await Task.CompletedTask;
    }
}