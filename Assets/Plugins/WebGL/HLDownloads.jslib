mergeInto(LibraryManager.library, {
  DownloadFile: function(ptr, length, filenamePtr, filenameLength) {
    try {
      var data = HEAPU8.slice(ptr, ptr + length);
      var blob = new Blob([data.buffer], { type: 'application/octet-stream' });
      var url = URL.createObjectURL(blob);
      var a = document.createElement('a');
      var filename = UTF8ToString(filenamePtr, filenameLength);
      a.href = url;
      a.download = filename || 'download.bin';
      document.body.appendChild(a);
      a.click();
      document.body.removeChild(a);
      setTimeout(function() { URL.revokeObjectURL(url); }, 0);
    } catch (e) {
      console.error('[HL WebGL] DownloadFile error:', e);
    }
  }
});


