#pragma once
#include "iterator.hpp"

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue>::iterator::iterator(
     std::stack<std::pair<node*,int>> const &path):
    _path(path),
    _item_index(0)
{
    if (_path.empty())
        return;

    while (_path.top().first->subtrees[0]!=nullptr)
    {
        _path.push(std::pair(_path.top().first->subtrees[0], -1));
    }

}


template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator & b_tree<tkey, tvalue>::iterator::operator++()
{

    if (_path.empty())
        return *this;

    //если не пусто то спуститься?
    //

    if (_item_index!=_path.top().first->virtual_size)
    {
        if (_path.top().first->subtrees[_item_index+1]==nullptr)
        {
            ++_item_index;
        }
        else
        {

            _path.push(std::pair(_path.top().first->subtrees[_item_index+1],  -(_item_index+1)-1 ));
            while (_path.top().first->subtrees[0]!=nullptr)
            {
                _path.push(std::pair(_path.top().first->subtrees[0], -1));
            }

            //СПУСК ВПРАВО
        }

        return *this;
    }
    else
    {
        _path.pop();
        if (_path.empty()) return *this;

        _item_index = -_path.top().second-1;
        return *this;
    }
}











template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator b_tree<tkey, tvalue>::iterator::operator++(int)
{
    auto this_copy = *this;
    ++*this;
    return this_copy;
}

template<typename tkey, typename tvalue>
bool b_tree<tkey, tvalue>::iterator::operator==(iterator const &other) const
{
    if (_path.empty() && other._path.empty())
        return true;

    if (_path.empty() || other._path.empty())
        return false;

    return _path.top() == other._path.top() && _item_index == other._item_index;
}

template<typename tkey, typename tvalue>
bool b_tree<tkey, tvalue>::iterator::operator!=(iterator const &other) const
{
    return !(*this == other);
}

template<typename tkey, typename tvalue>
std::tuple<tkey, tvalue &, size_t, size_t> b_tree<tkey, tvalue>::iterator::operator*()
{
    if (_path.empty())
    {
        throw std::out_of_range("unmock end iterator");
    }

    //TODO: Whats the values
    auto &item = _path.top().first->items[_item_index];
    return std::tuple<tkey, tvalue &, size_t, size_t>(
            item.key,
            item.value,
            0,
            0);
}