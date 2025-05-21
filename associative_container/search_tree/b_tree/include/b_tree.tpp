#pragma once
#include <format>

#include "b_tree.hpp"

#pragma region Constructors

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue>::b_tree(size_t t, std::function<bool(tkey const &, tkey const &)> comparer):
    _root(nullptr),
    _elements_count(0),
    _comparer(comparer)
{
    if (t<2)
    {
        throw std::invalid_argument("Degree must be more than 1");
    }

    _degree = t;
}

#pragma endregion

#pragma region Tree methods

template<typename tkey, typename tvalue>
void b_tree<tkey, tvalue>::insert(tkey const &key, tvalue const &value)
{
    throw std::exception();

    ++_elements_count;
}

template<typename tkey, typename tvalue>
void b_tree<tkey, tvalue>::insert(tkey const &key, tvalue &&value)
{
    throw std::exception();

    ++_elements_count;
}

template<typename tkey, typename tvalue>
void b_tree<tkey, tvalue>::update(tkey const &key, tvalue const &value)
{
    throw std::exception();
}

template<typename tkey, typename tvalue>
void b_tree<tkey, tvalue>::update(tkey const &key, tvalue &&value)
{
    throw std::exception();
}

template<typename tkey, typename tvalue>
void b_tree<tkey, tvalue>::obtain_node(tkey const &key)
{
    auto current = _root;
    if (current == nullptr)
    {
        return;
    }

    int start_index = 0;
    int end_index = current->virtual_size - 1;

    while (start_index != end_index)
    {
        int current_index = start_index + (end_index - start_index) / 2;
        if (key == current->items[current_index].key)
        {
            ////
            return;
        }
        else if (key < current->items[current_index].key)
        {
            end_index = current_index-1;
        }
        else
        {
            start_index = current_index+1;
        }
    }

    //в стек. если найдено то с + иначе с -

}

template<typename tkey, typename tvalue>
tvalue & b_tree<tkey, tvalue>::obtain(tkey const &key)
{
    obtain_node(key);
    if (_stack.empty())
    {
        throw std::out_of_range(
            std::format("b_tree::obtain: key {} not found", key));
    }




///

    return _stack.top();
}

template<typename tkey, typename tvalue>
tvalue b_tree<tkey, tvalue>::dispose(tkey const &key)
{
    throw std::exception();

    --_elements_count;
}

template<typename tkey, typename tvalue>
std::vector<typename associative_container<tkey, tvalue>::key_value_pair> b_tree<tkey, tvalue>::obtain_between(
    tkey const &lower_bound, tkey const &upper_bound, bool lower_bound_inclusive, bool upper_bound_inclusive)
{
    throw std::exception();
}

#pragma endregion

#pragma region Iterators

template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator b_tree<tkey, tvalue>::begin() const
{
    std::stack<node *> path;
    // TODO: initialize stack

    return iterator(path);
}

template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator b_tree<tkey, tvalue>::end() const
{
    return iterator(std::stack<node *>());
}

template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator_const b_tree<tkey, tvalue>::cbegin() const
{
    std::stack<node *> path;
    // TODO: initialize stack

    return iterator_const(path);
}

template<typename tkey, typename tvalue>
typename b_tree<tkey, tvalue>::iterator_const b_tree<tkey, tvalue>::cend() const
{
    return iterator_const(std::stack<node *>());
}

#pragma endregion

#pragma region Rool of five

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue>::b_tree(b_tree const &other)
{
}

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue> & b_tree<tkey, tvalue>::operator=(b_tree const &other)
{
}

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue>::b_tree(b_tree &&other) noexcept
{
}

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue> & b_tree<tkey, tvalue>::operator=(b_tree &&other) noexcept
{
}

template<typename tkey, typename tvalue>
b_tree<tkey, tvalue>::~b_tree() noexcept
{
}

#pragma endregion
