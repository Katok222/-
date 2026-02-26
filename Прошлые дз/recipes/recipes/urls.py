from django.urls import path
from .views import home_page, recipe_view  # Импортируем обе функции

urlpatterns = [
    path('', home_page, name='home'),      # Обработка корневого URL
    path('<str:dish>/', recipe_view, name='recipe'),  # Обработка рецептов
]