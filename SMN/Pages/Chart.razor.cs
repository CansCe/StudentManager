using AntDesign.Charts;
using Microsoft.AspNetCore.Components;
using SMN.Common.Dtos.Student;
using SMN.Common.IServices;

namespace SMN.Pages
{
    public partial class Chart : ComponentBase
    {
        [Inject] IStudentGrpcService StudentService { get; set; } = default!;

        private bool loading = true;
        private List<ClassChartData> classCharts = new();
        private HashSet<string> loadedTabs = new();
        private List<StudentDto>? cachedStudents = null;
        private string? _activeTabKey;
        
        private string? activeTabKey
        {
            get => _activeTabKey;
            set
            {
                if (_activeTabKey != value)
                {
                    _activeTabKey = value;
                    if (!string.IsNullOrEmpty(value))
                    {
                        _ = LoadChartDataForTab(value);
                    }
                }
            }
        }

        readonly LineConfig lineChartConfig = new LineConfig
        {
            XField = "studentName",
            YField = "score",
            Smooth = true
        };

        protected override async Task OnInitializedAsync()
        {
            await LoadClassMetadata();
            await base.OnInitializedAsync();
        }

        private async Task LoadClassMetadata()
        {
            try
            {
                loading = true;
                StateHasChanged();

                var request = new StudentRequest
                {
                    PageNumber = 1,
                    PageSize = 1000,
                    SearchTerm = string.Empty
                };

                var response = await StudentService.GetAllStudentsAsync(request);

                if (response?.Data?.Items != null)
                {
                    // Cache all students for lazy loading (including those without scores)
                    cachedStudents = response.Data.Items
                        .Where(s => !string.IsNullOrEmpty(s.ClassName))
                        .ToList();

                    // Group by class to get metadata - include all students
                    var classesMetadata = cachedStudents
                        .GroupBy(s => new { s.ClassId, s.ClassName, s.Subject })
                        .OrderBy(g => g.Key.ClassName)
                        .ToList();

                    classCharts = new List<ClassChartData>();

                    foreach (var classGroup in classesMetadata)
                    {
                        var allStudents = classGroup.ToList();
                        // Only students with scores for average calculation and charting
                        var studentsWithScores = allStudents.Where(s => s.Score.HasValue).ToList();
                        var averageScore = studentsWithScores.Any() ? studentsWithScores.Average(s => s.Score ?? 0) : 0;

                        classCharts.Add(new ClassChartData
                        {
                            ClassId = classGroup.Key.ClassId,
                            ClassName = classGroup.Key.ClassName ?? "Unknown",
                            Subject = classGroup.Key.Subject ?? "Unknown",
                            StudentCount = allStudents.Count, // Total student count
                            AverageScore = (decimal)averageScore, // Average of students with scores
                            ChartData = Array.Empty<object>() // Will be loaded lazily
                        });
                    }

                    // Set the first tab as active to trigger lazy loading
                    if (classCharts.Any())
                    {
                        var firstTabKey = classCharts[0].ClassId?.ToString() ?? "0";
                        activeTabKey = firstTabKey;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading class metadata: {ex.Message}");
            }
            finally
            {
                loading = false;
                StateHasChanged();
            }
        }

        private async Task LoadChartDataForTab(string tabKey)
        {
            if (loadedTabs.Contains(tabKey))
            {
                return; // Already loaded
            }

            var classChart = classCharts.FirstOrDefault(c => 
                (c.ClassId?.ToString() ?? classCharts.IndexOf(c).ToString()) == tabKey);

            if (classChart == null || classChart.ChartData.Length > 0)
            {
                return; // Already has data or not found
            }

            if (cachedStudents == null)
            {
                return; // No cached data available
            }

            try
            {
                // Use cached students instead of making another API call
                // Filter to only students with scores for charting
                var students = cachedStudents
                    .Where(s => s.ClassId == classChart.ClassId 
                        && s.ClassName == classChart.ClassName
                        && s.Subject == classChart.Subject
                        && s.Score.HasValue) // Only include students with scores for charting
                    .OrderBy(s => s.FullName)
                    .ToList();

                var chartData = students
                    .Select((s, index) => new
                    {
                        studentName = s.FullName,
                        score = s.Score ?? 0,
                        index = index + 1
                    })
                    .Cast<object>()
                    .ToArray();

                classChart.ChartData = chartData;
                loadedTabs.Add(tabKey);
                await Task.CompletedTask; // Keep method async for future API calls if needed
                StateHasChanged();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading chart data for tab {tabKey}: {ex.Message}");
            }
        }

    }
}

