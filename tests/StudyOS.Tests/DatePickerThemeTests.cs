using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class DatePickerThemeTests
{
    [Fact]
    public void DatePicker_UsesDarkInputAndCalendar_AndCalendarSelectionUpdatesPicker()
    {
        WpfTestRuntime.Run(() =>
        {
            var window = new Window
            {
                Width = 420,
                Height = 140,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false
            };
            try
            {
                var picker = new DatePicker
                {
                    Width = 320,
                    Height = 42,
                    SelectedDate = new DateTime(2026, 1, 15)
                };
                window.Content = picker;
                window.Show();
                picker.UpdateLayout();
                picker.ApplyTemplate();

                Assert.NotNull(picker.Template);
                var textBox = picker.Template.FindName("PART_TextBox", picker) as DatePickerTextBox;
                var button = picker.Template.FindName("PART_Button", picker) as Button;
                var popup = picker.Template.FindName("PART_Popup", picker) as Popup;
                Assert.NotNull(textBox);
                Assert.NotNull(button);
                Assert.NotNull(popup);

                var expectedBackground = (Brush)Application.Current.Resources["InputBackgroundBrush"];
                Assert.Equal(expectedBackground, textBox.Background);
                Assert.False(string.IsNullOrWhiteSpace(textBox.Text));

                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                picker.UpdateLayout();
                Assert.True(picker.IsDropDownOpen);
                var calendar = popup.Child as Calendar;
                Assert.NotNull(calendar);
                Assert.NotNull(calendar.Template);
                Assert.Equal(expectedBackground, calendar.Background);
                calendar.Measure(new Size(320, 320));
                calendar.Arrange(new Rect(0, 0, 320, 320));
                calendar.UpdateLayout();
                var calendarItem = Assert.IsType<CalendarItem>(calendar.Template.FindName("PART_CalendarItem", calendar));
                Assert.Equal(expectedBackground, calendarItem.Background);
                Assert.NotNull(calendarItem.Template);
                calendarItem.ApplyTemplate();
                calendarItem.UpdateLayout();
                Assert.Same(Application.Current.Resources["BlackCalendarItemStyle"], calendarItem.Style);

                var monthView = calendarItem.Template.FindName("PART_MonthView", calendarItem) as Grid;
                var yearView = calendarItem.Template.FindName("PART_YearView", calendarItem) as Grid;
                Assert.NotNull(monthView);
                Assert.NotNull(yearView);
                Assert.Equal(49, monthView.Children.Count);
                Assert.Equal(12, yearView.Children.Count);
                var dayButton = Assert.IsType<CalendarDayButton>(
                    monthView.Children.OfType<CalendarDayButton>().First(item => !item.IsInactive));
                Assert.Same(Application.Current.Resources["BlackCalendarDayButtonStyle"], dayButton.Style);
                Assert.Equal(Application.Current.Resources["TextPrimaryBrush"], dayButton.Foreground);

                calendar.DisplayMode = CalendarMode.Year;
                calendar.UpdateLayout();
                Assert.Equal(Visibility.Visible, yearView.Visibility);
                Assert.Equal(Visibility.Hidden, monthView.Visibility);
                calendar.DisplayMode = CalendarMode.Month;
                calendar.UpdateLayout();
                Assert.Equal(Visibility.Visible, monthView.Visibility);
                Assert.Equal(Visibility.Hidden, yearView.Visibility);

                calendar.SelectedDate = new DateTime(2026, 2, 20);
                Assert.Equal(new DateTime(2026, 2, 20), picker.SelectedDate);
                picker.IsDropDownOpen = false;
            }
            finally
            {
                window.Close();
            }
        });
    }
}
