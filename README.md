<div align="center">
  <h3>Image-Viewer</h3>
  <p>Original Development by ImagingSolution</p>
  <hr>
</div>

### 概要

オリジナルは Imaging Solutionのブログ [【C#】画像ファイルビューアー（ソースコード付き）](https://imagingsolution.net/program/csharp/image-file-viewer/)に掲載されているアフィン変換を用いた画像ビューワーです。本リポジトリに公開されているソースコードは、オリジナルの機能に加えて、自分の欲しいと思った機能をいくつか実装したものになります。

<br>

<table>
  <tr>
    <td>Fig.1</td>
    <td>Fig.2</td>
  </tr>
  <tr>
    <td>
      <a href="#">
        <img src="./assets/screenie/IV-01.png" width="300">
      </a>
    </td>
    <td>
      <a href="#">
        <img src="./assets/screenie/IV-02.png" width="300">
      </a>
    </td>
  </tr>
</table>

<br>

### 技術スタック

<table>
  <tr>
    <td>言語</td>
    <td>C#</td>
  </tr>
  <tr>
    <td>実行環境</td>
    <td>.NET Framework 4.8</td>
  </tr>
  <tr>
    <td>ビルド/依存関係</td>
    <td>MSBuild, NuGet</td>
  </tr>
</table>

<br>

### 追加機能

- **最前面モードの実装**
  - Windowを常に最前面に表示するモードを追加しました。  
  - メニューの「表示」→「最前面モード」で切り替え可能です。

<br>

- **画像切り替え時の拡大率の固定**
  - 画像を切り替える際に、拡大率を固定する機能を追加しました。

<br>

- **画像のCopy&Pasteに対応**
  - 画像をCopy&Pasteできるようにしました。
  - クリップボードの画像を貼り付けることができます。

<br>

### ビルド

1. Clone

    ```bash
    git clone https://github.com/Sakamochanq/Image-Viewer.git
    ```

<br>

2. `ImageViewer.sln` を開く

<br>

3. NuGetパッケージを復元する

    ```bash
    nuget restore
    ```

<br>

4. ビルドボタンを押す


<br>

### License

- Copyright (c) Imaging Solution 2026  
  - [https://github.com/ImagingSolution/ImageViewer](https://github.com/ImagingSolution/ImageViewer)

<br>

### 著者

Sakamochanq

<br>
<br>
