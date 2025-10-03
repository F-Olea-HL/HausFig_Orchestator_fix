mergeInto(LibraryManager.library, {
  HL_GetBootParams: function() {
    try {
      var p = (typeof window !== 'undefined' && window.HL_BOOT_PARAMS) ? window.HL_BOOT_PARAMS : {};
      var json = JSON.stringify(p);
      var len = lengthBytesUTF8(json) + 1;
      var ptr = _malloc(len);
      stringToUTF8(json, ptr, len);
      return ptr;
    } catch (e) {
      var fallback = '{}';
      var len2 = lengthBytesUTF8(fallback) + 1;
      var ptr2 = _malloc(len2);
      stringToUTF8(fallback, ptr2, len2);
      return ptr2;
    }
  }
});


