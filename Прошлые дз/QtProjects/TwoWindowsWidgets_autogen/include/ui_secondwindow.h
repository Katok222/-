/********************************************************************************
** Form generated from reading UI file 'secondwindow.ui'
**
** Created by: Qt User Interface Compiler version 6.10.1
**
** WARNING! All changes made in this file will be lost when recompiling UI file!
********************************************************************************/

#ifndef UI_SECONDWINDOW_H
#define UI_SECONDWINDOW_H

#include <QtCore/QVariant>
#include <QtWidgets/QApplication>
#include <QtWidgets/QDialog>
#include <QtWidgets/QLabel>
#include <QtWidgets/QPushButton>
#include <QtWidgets/QVBoxLayout>
#include <QtWidgets/QWidget>

QT_BEGIN_NAMESPACE

class Ui_SecondWindow
{
public:
    QWidget *widget;
    QVBoxLayout *verticalLayout;
    QLabel *labelReceived;
    QPushButton *pushButtonClose;

    void setupUi(QDialog *SecondWindow)
    {
        if (SecondWindow->objectName().isEmpty())
            SecondWindow->setObjectName("SecondWindow");
        SecondWindow->resize(400, 300);
        widget = new QWidget(SecondWindow);
        widget->setObjectName("widget");
        widget->setGeometry(QRect(30, 40, 94, 36));
        verticalLayout = new QVBoxLayout(widget);
        verticalLayout->setObjectName("verticalLayout");
        verticalLayout->setContentsMargins(0, 0, 0, 0);
        labelReceived = new QLabel(widget);
        labelReceived->setObjectName("labelReceived");

        verticalLayout->addWidget(labelReceived);

        pushButtonClose = new QPushButton(widget);
        pushButtonClose->setObjectName("pushButtonClose");

        verticalLayout->addWidget(pushButtonClose);


        retranslateUi(SecondWindow);

        QMetaObject::connectSlotsByName(SecondWindow);
    } // setupUi

    void retranslateUi(QDialog *SecondWindow)
    {
        SecondWindow->setWindowTitle(QCoreApplication::translate("SecondWindow", "Dialog", nullptr));
        labelReceived->setText(QCoreApplication::translate("SecondWindow", "\320\242\320\265\320\272\321\201\321\202 \320\270\320\267 \320\277\320\265\321\200\320\262\320\276\320\263\320\276 \320\276\320\272\320\275\320\260", nullptr));
        pushButtonClose->setText(QCoreApplication::translate("SecondWindow", "\320\227\320\260\320\272\321\200\321\213\321\202\321\214", nullptr));
    } // retranslateUi

};

namespace Ui {
    class SecondWindow: public Ui_SecondWindow {};
} // namespace Ui

QT_END_NAMESPACE

#endif // UI_SECONDWINDOW_H
