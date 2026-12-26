using System;
using System.IO;
using System.Text.Json;
using Gonekar.Training;

var lesson = JsonSerializer.Deserialize<Lesson>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"Sorting.json")),
    new JsonSerializerOptions { IncludeFields = true });
int tests = 0;
void Check(bool value)
{
    if (!value) throw new Exception($"Failed check {tests+1}");
    tests++;
}
var s = new Session(lesson);
Check(s.Count == 5 && s.Total == 2 && !s.Previous());
Check(s.Next() && !s.Next());
Check(!s.Select("circle") && s.Retry);
Check(s.Select("square") && s.Next());
Check(!s.Answer(-1) && !s.Retry);
Check(!s.Answer(0) && !s.Next());
Check(s.Answer(1) && s.Score == 0);
Check(s.Previous() && s.Ready && s.Next() && s.Ready);
Check(s.Next() && s.Select("circle") && s.Next());
Check(s.Answer(1) && s.Score == 1);
Check(s.Previous() && s.Next() && !s.Answer(1) && s.Score == 1);
Check(s.Next() && s.Finished && !s.Next() && !s.Previous());
Check(new Session(lesson).Score == 0);
foreach (var invalid in new Action[]{()=>lesson.steps[2].correctOneBased=8,
    ()=>lesson.steps[1].hi="", ()=>lesson.steps=null})
{
    invalid();
    try { lesson.Validate(); Check(false); }
    catch(ArgumentException) { Check(true); }
}
Console.WriteLine($"{tests} checks passed");
