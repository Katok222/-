from rest_framework import permissions


class IsOwnerOrReadOnly(permissions.BasePermission):
    """
    Разрешение:
    - Читать объявления может любой.
    - Изменять/Удалять — только сам владелец.
    """
    def has_permission(self, request, view):
        # Для создания — только аутентифицированный пользователь
        if request.method in ('POST', 'PUT', 'DELETE', 'PATCH'):
            return request.user.is_authenticated
        return True

    def has_object_permission(self, request, view, obj):
        # Для чтения — любые пользователи
        if request.method in permissions.SAFE_METHODS:
            return True
        # Для изменения — только владелец объявления
        return obj.creator == request.user
