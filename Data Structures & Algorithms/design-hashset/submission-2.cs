public class MyHashSet {

    private int[] array = new int[2000000];
    public MyHashSet() {
        array[0] = -1;
    }
    
    public void Add(int key) {
        array[key] = key;
    }
    
    public void Remove(int key) {
        array[key] = -1;
    }
    
    public bool Contains(int key) {
        if(key == 0)
            return array[key] != -1;
        return array[key] != -1 && array[key] != 0;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */