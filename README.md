# AutoUpdateSample

1. Tạo repo **public** trên GitHub.
2. Sửa `RepoUrl` trong `AutoUpdateSample/MainForm.cs`.
3. Push:

       git init -b main
       git add .
       git commit -m "init"
       git remote add origin https://github.com/USER/REPO.git
       git push -u origin main

4. Đợi tab **Actions** chạy xong, vào **Releases** tải file Setup.exe và cài.
5. Sửa code, commit, push. Mở lại app đã cài sẽ thấy hỏi cập nhật.
