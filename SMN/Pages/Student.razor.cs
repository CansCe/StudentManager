using AntDesign;
using Microsoft.AspNetCore.Components;
using SMN.Common.Dtos.Class;
using SMN.Common.Dtos.Student;
using SMN.Common.IServices;


namespace SMN.Pages
{
    public partial class Student : ComponentBase
    {
        [Inject] IStudentGrpcService studentService { get; set; }
        [Inject] IClassGrpcService classService { get; set; }
        [Inject] ModalService Modal { get; set; }
        [Inject] ConfirmService ComfirmService { get; set; }
        [Inject] NotificationService _notice { get; set; }

        private int[] pageSizeOptions = { 3, 5, 10, 20, 50 };
        private string searchTerm = string.Empty;
        private List<StudentDto> students = new();
        private List<StudentDto> filteredStudents = new();
        private bool isSortedAscending = true;
        private int _total;


        // SELECT
        private List<ClassDto> _classDtos = new();
        private ClassDto _selectedItem = new();
        private int? _selectedValue;


        private int pageNumber = 1;
        private int pageSize = 10;
        private int totalStudent = 0;
        private bool loading = false;


        protected override async Task OnInitializedAsync()
        {
            try
            {
                await LoadClass();
                await LoadStudentsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in OnInitializedAsync: {ex.Message}");
                await ShowMessageAsync("Error", $"Failed to initialize page: {ex.Message}");
            }
        }

        private async Task LoadStudentsAsync()
        {
            try
            {
                loading = true;
                StateHasChanged();

                var request = new StudentRequest { PageNumber = pageNumber, PageSize = pageSize, SearchTerm = searchTerm, Sort = isSortedAscending, ClassId = _selectedValue };

                var response = await studentService.GetAllStudentsAsync(request);

                if (response == null || response.Data == null)
                {
                    students = new List<StudentDto>();
                    totalStudent = 0;
                    filteredStudents = new List<StudentDto>();
                }
                else
                {
                    var items = response.Data.Items?.ToList() ?? new List<StudentDto>();

                    int startIndex = (pageNumber - 1) * pageSize + 1;
                    for (int i = 0; i < items.Count; i++)
                    {
                        items[i].RowNumber = startIndex + i;
                    }

                    students = items;
                    totalStudent = response.Data.TotalCount;
                    filteredStudents = new List<StudentDto>(students);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadStudentsAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                await ShowMessageAsync("Error", $"Failed to load students: {ex.Message}");
                students = new List<StudentDto>();
                filteredStudents = new List<StudentDto>();
                totalStudent = 0;
            }
            finally
            {
                loading = false;
                StateHasChanged();
            }
        }

        private async Task OnPageChanged(PaginationEventArgs args)
        {
            pageNumber = args.Page;
            await LoadStudentsAsync();
        }
        private async Task OnPageSizeChanged(PaginationEventArgs args)
        {
            pageSize = args.PageSize;
            pageNumber = 1;
            await LoadStudentsAsync();
        }

        private async Task LoadClass()
        {
            try
            {
                var classes = await classService.GetAllClassesAsync();
                if (classes != null && classes.Data != null)
                {
                    _classDtos = classes.Data.ToList();
                }
                else
                {
                    _classDtos = new List<ClassDto>();
                }
                _classDtos.Insert(0, new ClassDto { Id = null, ClassName = "All" });

                // Select default "All"
                if (_classDtos.Count > 0)
                {
                    _selectedItem = _classDtos[0];
                }
                _selectedValue = null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadClass: {ex.Message}");
                _classDtos = new List<ClassDto> { new ClassDto { Id = null, ClassName = "All" } };
                _selectedItem = _classDtos[0];
                _selectedValue = null;
            }
        }

        private async void OnSelectedItemChangedHandler(ClassDto classDto)
        {
            _selectedItem = classDto;
            _selectedValue = classDto?.Id;

            pageNumber = 1; // reset to page 1 when changing class
            await LoadStudentsAsync();
        }

        private async Task FilterStudents(ChangeEventArgs e)
        {
            searchTerm = e.Value?.ToString() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                filteredStudents = new List<StudentDto>(students);
            }
            else
            {
                await LoadStudentsAsync();
            }
        }

        private async Task OnSearch()
        {
            pageNumber = 1;
            await LoadStudentsAsync();
        }

        private async Task OnSearch(string value)
        {
            searchTerm = value;
            pageNumber = 1;
            await LoadStudentsAsync();
        }

        private async Task RefreshData()
        {
            await LoadStudentsAsync();
            await ShowMessageAsync("Refresh", "Data refreshed successfully");
        }


        private async Task ShowMessageAsync(string title, string description)
        {
            await _notice.Open(new NotificationConfig()
            {
                Message = title,
                Description = description
            });
        }

        // SORT

        private void SortByName()
        {
            filteredStudents = isSortedAscending
                ? filteredStudents.OrderBy(sv => sv.FullName).ToList()
                : filteredStudents.OrderByDescending(sv => sv.FullName).ToList();
            isSortedAscending = !isSortedAscending;
        }


        private async Task Delete(StudentDto row)
        {
            await studentService.DeleteStudentAsync(row.Id.ToString());

            var request = new StudentRequest { PageNumber = pageNumber, PageSize = pageSize };

            var response = await studentService.GetAllStudentsAsync(request);

            if (response == null || response.Data == null || response.Data.Items.Count == 0)
            {
                if (pageNumber > 1)
                {
                    pageNumber--;
                }
            }

            await LoadStudentsAsync();
        }


        private void Cancel()
        {
            return;
        }


    }
}
