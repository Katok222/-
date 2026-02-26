#include "mainwindow.h"
#include "./ui_mainwindow.h"
#include <QMessageBox>
#include "secondwindow.h"



MainWindow::MainWindow(QWidget *parent)
    : QMainWindow(parent)
    , ui(new Ui::MainWindow)
{
    ui->setupUi(this);
}

MainWindow::~MainWindow()
{
    delete ui;
}

void MainWindow::on_pushButtonOpen_clicked()
{
    QString text = ui->lineEditInput->text();

    if (text.trimmed().isEmpty())
    {
        QMessageBox::warning(this, "Ошибка", "Поле ввода не должно быть пустым!");
        return;
    }

    ui->labelInfo->setText("Введено: " + text);
    SecondWindow w(this);

    connect(this, &MainWindow::sendText,
            &w, &SecondWindow::setText);

    emit sendText(text);

    w.exec();


}

