using System;

namespace day_4;

public class PhotoBook
{
    private int numPages;

    public PhotoBook()
    {
        numPages = 16;
    }

    public PhotoBook(int numPages)
    {
        this.numPages = numPages;
    }

    public int GetNumberPages()
    {
        return numPages;
    }
}

public class BigPhotoBook:PhotoBook
{
    public BigPhotoBook() : base(64)
    {
    }

}

