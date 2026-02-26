from django.contrib import admin
from .models import Teacher, Student  # импортируем модели

admin.site.register(Teacher)
admin.site.register(Student)
