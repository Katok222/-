from django.contrib import admin
from django.urls import path, include  # добавь include

urlpatterns = [
    path('admin/', admin.site.urls),
    path('catalog/', include('students.urls')),  # добавляем маршруты приложения
]
