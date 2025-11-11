
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using ImageManager.Desktop.Models;
using ImageManager.Desktop.Services;

namespace ImageManager.Desktop.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ApiService _apiService;
        private ImageDto? _selectedImage;

        public ObservableCollection<ImageDto> Images { get; } = new ObservableCollection<ImageDto>();

        public ImageDto? SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                OnPropertyChanged(nameof(SelectedImage));
                OnPropertyChanged(nameof(IsImageSelected));
            }
        }

        public bool IsImageSelected => SelectedImage != null;

        public ICommand LoadImagesCommand { get; }
        public ICommand AddImageCommand { get; }
        public ICommand EditImageCommand { get; }
        public ICommand DeleteImageCommand { get; }

        public MainViewModel()
        {
            _apiService = new ApiService();

            LoadImagesCommand = new RelayCommand(async _ => await LoadImagesAsync());
            AddImageCommand = new RelayCommand(_ => AddImage());
            EditImageCommand = new RelayCommand(_ => EditImage(), _ => IsImageSelected);
            DeleteImageCommand = new RelayCommand(async _ => await DeleteImageAsync(), _ => IsImageSelected);

            LoadImagesCommand.Execute(null!);
        }

        private async Task LoadImagesAsync()
        {
            try
            {
                var images = await _apiService.GetAllImagesAsync();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Images.Clear();
                    if (images != null)
                    {
                        foreach (var image in images.OrderByDescending(i => i.CreatedDate))
                        {
                            Images.Add(image);
                            image.OnPropertyChanged(nameof(image.ImagePreview));
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображений: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AddImage()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Добавить изображение",
                Filter = "Изображения (*.jpg; *.jpeg; *.png; *.gif; *.bmp; *.tiff; *.webp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff;*.webp|Все файлы (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;

                    await _apiService.AddImageAsync(openFileDialog.FileName);
                    await LoadImagesAsync();

                    MessageBox.Show("Изображение успешно добавлено", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        private async void EditImage()
        {
            if (SelectedImage == null) return;

            var openFileDialog = new OpenFileDialog
            {
                Title = "Изменить изображение",
                Filter = "Изображения (*.jpg; *.jpeg; *.png; *.gif; *.bmp; *.tiff; *.webp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp;*.tiff;*.webp|Все файлы (*.*)|*.*",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    Mouse.OverrideCursor = Cursors.Wait;

                    await _apiService.UpdateImageAsync(SelectedImage.Id, openFileDialog.FileName);
                    await LoadImagesAsync();

                    MessageBox.Show("Изображение успешно изменено", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
                finally
                {
                    Mouse.OverrideCursor = null;
                }
            }
        }

        private async Task DeleteImageAsync()
        {
            if (SelectedImage == null) return;

            var result = MessageBox.Show("Вы уверены что хотите удалить это изображение?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _apiService.DeleteImageAsync(SelectedImage.Id);
                    await LoadImagesAsync();
                    MessageBox.Show("Изображение удалено", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления изображения: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}