REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /data/data/org.safeloop.app/files/applog.sqlite-wal
REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /sdcard/applog.sqlite
REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /sdcard/safeloop3.sqlite
REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /sdcard/safeloop3.sqlite-wal

REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb -d shell "run-as org.safeloop.app cp /data/user/0/org.safeloop.app/files/safeloop3.sqlite /" 
REM %LOCALAPPDATA%\Android\sdk\platform-tools\adb -d shell "run-as org.safeloop.app cp /data/user/0/org.safeloop.app/files/safeloop3.sqlite-wal /" 
%LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /sdcard/safeloop51.sqlite
%LOCALAPPDATA%\Android\sdk\platform-tools\adb pull /sdcard/safeloop51.sqlite-wal

