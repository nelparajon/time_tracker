# Avalonia MVVM Skill

The UI uses Avalonia with the MVVM pattern.

Structure:

Views
ViewModels

ViewModels responsibilities:

* Manage UI state
* Call UseCases
* Expose ObservableCollection for lists

ViewModels must not:

* Access DbContext
* Access repositories directly
* Contain domain business logic

Typical application flow:

View → ViewModel → UseCase → Repository → Domain
