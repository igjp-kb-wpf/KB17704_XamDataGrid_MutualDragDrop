using Infragistics.Windows;
using Infragistics.Windows.DataPresenter;
using KB17704_WpfApp1.Model;
using System;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace KB17704_WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // ドラッグ開始時の処理
    // ドラッグ元のデータレコードからPlayerオブジェクトを取得し、ドラッグデータに設定する
    // ドラッグ元のPlayerオブジェクトが取得できない場合、ドラッグをキャンセルする
    private void DragSource_DragStart(object sender, Infragistics.DragDrop.DragDropStartEventArgs e)
    {
        var dragSourcePlayer = GetPlayer(GetDataRecord(GetDataRecordPresenterFromAncestor(e.OriginalDragSource as FrameworkElement)));

        if (dragSourcePlayer is null)
        {
            e.Cancel = true;
            return;
        }

        e.Data = dragSourcePlayer;
    }

    // ドラッグオーバー時の処理
    // ドロップ先がスクロールバーまたはヘッダーレコードの場合、ドロップ不可の操作とする
    // それ以外の場合、デフォルトの操作にする
    private void DragSource_DragOver(object sender, Infragistics.DragDrop.DragDropMoveEventArgs e)
    {
        var element = VisualTreeHelper.HitTest(this, e.GetPosition(this));
        if (element is null)
        {
            e.OperationType = null;
            return;
        }

        var scrollBar = Utilities.GetAncestorFromType(element.VisualHit, typeof(ScrollBar), false);
        if (element.VisualHit is ScrollBar || scrollBar is not null)
        {
            e.OperationType = Infragistics.DragDrop.OperationType.DropNotAllowed;
            return;
        }

        var recordPresenter = Utilities.GetAncestorFromType(element.VisualHit, typeof(DataRecordPresenter), false) as DataRecordPresenter;
        if (recordPresenter is { IsHeaderRecord: true })
        {
            e.OperationType = Infragistics.DragDrop.OperationType.DropNotAllowed;
            return;
        }

        e.OperationType = null;
    }

    // ドロップ時の処理
    // ドラッグデータからPlayerオブジェクトを取得し、ドラッグ元とドロップ先のデータソースを更新する
    // ドロップ不可の場合、何もしない
    // ドラッグ元とドロップ先のPlayerオブジェクトが同じ場合、何もしない
    // ドロップ先のPlayerオブジェクトが取得できた場合、その位置に挿入する
    // ドロップ先のPlayerオブジェクトが取得できなかった場合、ドロップ先のデータソースの最後に挿入する
    // 挿入後、挿入したレコードをアクティブかつ選択状態にする
    private void DragSource_Drop(object sender, Infragistics.DragDrop.DropEventArgs e)
    {
        if (e.OperationType == Infragistics.DragDrop.OperationType.DropNotAllowed)
        {
            return;
        }

        // ドラッグ元の各種オブジェクト（DataRecordPresenter、XamDataGrid、DataSource）を取得
        // ※ドラッグ元の情報はe.DragSourceを起点に取得できる
        var sourceDataRecordPresenter = (e.DragSource as FrameworkElement)?.TemplatedParent as DataRecordPresenter;
        if (sourceDataRecordPresenter?.DataPresenter is not XamDataGrid sourceXamDataGrid) return;
        if (sourceXamDataGrid.DataSource is not ObservableCollection<Player> sourcePlayerCollection) return;

        if (e.Data is not Player draggedPlayer) return;

        // ドロップ先の各種オブジェクト（DataRecordPresenter、XamDataGrid、DataSource）を取得
        // ※ドロップ先の情報はマウスカーソル位置（e.GetPosition(this)）を起点に取得する
        var dropTargetVisualHitElement = VisualTreeHelper.HitTest(this, e.GetPosition(this))?.VisualHit;
        if (dropTargetVisualHitElement is null) return;

        var dropTargetDataRecordPresenter = dropTargetVisualHitElement as DataRecordPresenter
            ?? GetDataRecordPresenterFromAncestor(dropTargetVisualHitElement as FrameworkElement);

        var dropTargetXamDataGrid = Utilities.GetAncestorFromType(dropTargetDataRecordPresenter ?? dropTargetVisualHitElement as FrameworkElement, typeof(XamDataGrid), false) as XamDataGrid;
        if (dropTargetXamDataGrid?.DataSource is not ObservableCollection<Player> dropTargetPlayerCollection) return;

        var dropTargetPlayer = GetPlayer(GetDataRecord(dropTargetDataRecordPresenter));

        if (sourceXamDataGrid == dropTargetXamDataGrid || draggedPlayer == dropTargetPlayer)
        {
            return;
        }

        // ドラッグ元とドラッグ先の各XamDataGridのデータソースのコレクションの更新
        var removeIdx = sourcePlayerCollection.IndexOf(draggedPlayer);
        if (removeIdx != -1 && draggedPlayer != dropTargetPlayer)
        {
            sourcePlayerCollection.RemoveAt(removeIdx);
        }

        var insertIdx = dropTargetPlayer is null ? -1 : dropTargetPlayerCollection.IndexOf(dropTargetPlayer);
        if (insertIdx >= 0)
        {
            dropTargetPlayerCollection.Insert(++insertIdx, draggedPlayer);
        }
        else
        {
            dropTargetPlayerCollection.Add(draggedPlayer);
            insertIdx = dropTargetPlayerCollection.Count - 1;
        }

        dropTargetXamDataGrid.Records[insertIdx].IsActive = true;
        dropTargetXamDataGrid.Records[insertIdx].IsSelected = true;
    }

    private DataRecordPresenter? GetDataRecordPresenterFromAncestor(FrameworkElement? element)
        => element is null ? null : Utilities.GetAncestorFromType(element, typeof(DataRecordPresenter), false) as DataRecordPresenter;

    private DataRecordPresenter? GetDataRecordPresenterFromDescendant(FrameworkElement? element)
        => element is null ? null : Utilities.GetDescendantFromType(element, typeof(DataRecordPresenter), false) as DataRecordPresenter;

    private DataRecord? GetDataRecord(DataRecordPresenter? dataRecordPresenter)
        => dataRecordPresenter?.Record as DataRecord;

    private Player? GetPlayer(DataRecord? dataRecord)
        => dataRecord?.DataItem as Player;
}