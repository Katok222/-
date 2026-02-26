#include "secondwindow.h"
#include "ui_secondwindow.h"

SecondWindow::SecondWindow(QWidget *parent)
    : QDialog(parent)
    , ui(new Ui::SecondWindow)
{
    ui->setupUi(this);
    connect(ui->pushButtonClose, &QPushButton::clicked,
            this, &SecondWindow::close);

}

SecondWindow::~SecondWindow()
{
    delete ui;
}
void SecondWindow::setText(const QString &text)
{
    ui->labelReceived->setText(text);
}
