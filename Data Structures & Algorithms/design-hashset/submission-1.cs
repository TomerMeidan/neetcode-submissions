public class MyHashSet {

    private int[] array = new int[2000000];
    public MyHashSet() {
        for(int i = 0 ; i < array.Length ; i++){
            array[i] = -1;
        }
    }
    
    public void Add(int key) {
        array[key] = key;
    }
    
    public void Remove(int key) {
        array[key] = -1;
    }
    
    public bool Contains(int key) {
        return array[key] != -1;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */