from rest_framework import generics
from rest_framework.permissions import IsAuthenticated
from .models import Advertisement
from .serializers import AdvertisementSerializer
from .permissions import IsOwnerOrReadOnly


class AdvertisementListCreateAPIView(generics.ListCreateAPIView):
    """Для создания и получения списка объявлений."""
    serializer_class = AdvertisementSerializer
    permission_classes = [IsAuthenticated]
    queryset = Advertisement.objects.all()


class AdvertisementRetrieveUpdateDestroyAPIView(generics.RetrieveUpdateDestroyAPIView):
    """Для получения, изменения и удаления конкретного объявления."""
    serializer_class = AdvertisementSerializer
    permission_classes = [IsOwnerOrReadOnly]
    queryset = Advertisement.objects.all()
